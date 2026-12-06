import { TestBed } from '@angular/core/testing';
import { HttpClient, HttpErrorResponse, provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { authInterceptor } from './auth-interceptor';
import { AuthService, getAuthErrorMessage } from './auth-service';

describe('AuthService', () => {
  let service: AuthService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(AuthService);
    httpTesting = TestBed.inject(HttpTestingController);
    localStorage.removeItem('movies.auth.token');
    localStorage.removeItem('movies.auth.refresh-token');
  });

  afterEach(() => {
    httpTesting.verify();
    localStorage.removeItem('movies.auth.token');
    localStorage.removeItem('movies.auth.refresh-token');
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('shows backend validation and credential errors instead of a generic fallback', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { errors: ['Invalid email or password'] }
    });

    expect(getAuthErrorMessage(error, 'Could not update account.')).toBe('Invalid email or password');
  });

  it('requests the signed-in user profile', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', token);

    service.getCurrentProfile().subscribe((profile) => {
      expect(profile.login).toBe('person');
    });
    const request = httpTesting.expectOne('/api/profile/me');
    expect(request.request.method).toBe('GET');
    expect(request.request.headers.get('Authorization')).toBe(`Bearer ${token}`);
    request.flush({
      id: 'user-id',
      login: 'person',
      email: 'person@example.com',
      userName: 'Person',
      surname: 'Example',
      city: 'Helsinki',
      favouriteGenre: 'Drama'
    });
  });

  it('stores the returned token and restores the current user from its claims', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      role: 'User',
      permission: 'movies.publish',
      exp: Math.floor(Date.now() / 1000) + 3600
    });

    service.login({ Email: 'person@example.com', Password: 'Password1!' }).subscribe();
    const request = httpTesting.expectOne('/api/auth/login');
    expect(request.request.body).toEqual({ Email: 'person@example.com', Password: 'Password1!' });
    request.flush({ token, refreshToken: 'refresh-token' });

    expect(localStorage.getItem('movies.auth.token')).toBe(token);
    expect(localStorage.getItem('movies.auth.refresh-token')).toBe('refresh-token');
    expect(service.currentUser()).toEqual({
      id: 'user-id',
      login: 'person',
      email: 'person@example.com',
      roles: ['User'],
      permissions: ['movies.publish']
    });
  });

  it('restores the current user from a persisted token on startup', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      role: 'Admin',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', token);

    service.checkAuth().subscribe();
    expect(service.currentUser()).toEqual({
      id: 'user-id',
      login: 'person',
      email: 'person@example.com',
      roles: ['Admin'],
      permissions: []
    });
  });

  it('refreshes an expired access token on startup and stores the rotated refresh token', () => {
    const refreshedToken = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) - 1
    }));
    localStorage.setItem('movies.auth.refresh-token', 'old-refresh-token');

    service.checkAuth().subscribe((user) => {
      expect(user?.id).toBe('user-id');
    });

    const request = httpTesting.expectOne('/api/auth/refresh-token');
    expect(request.request.body).toEqual({ refreshToken: 'old-refresh-token' });
    request.flush({ token: refreshedToken, refreshToken: 'rotated-refresh-token' });

    expect(localStorage.getItem('movies.auth.token')).toBe(refreshedToken);
    expect(localStorage.getItem('movies.auth.refresh-token')).toBe('rotated-refresh-token');
  });

  it('does not authenticate a user after signup', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });

    service.signUp({
      Login: 'person',
      Password: 'Password1!',
      ConfirmPassword: 'Password1!',
      UserName: 'Person',
      Surname: 'Example',
      Age: 18,
      Email: 'person@example.com'
    }).subscribe();
    httpTesting.expectOne('/api/auth/signup').flush({ token });

    expect(service.currentUser()).toBeNull();
    expect(localStorage.getItem('movies.auth.token')).toBeNull();
  });

  it('updates account details and refreshes the displayed login', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', token);
    service.checkAuth().subscribe();

    service.updateAccount({
      Password: 'Password1!',
      NewLogin: 'new-person',
      NewCity: 'Helsinki',
      NewGenre: 'Drama'
    }).subscribe();
    const request = httpTesting.expectOne('/api/profile/update');
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({
      Password: 'Password1!',
      NewLogin: 'new-person',
      NewCity: 'Helsinki',
      NewGenre: 'Drama'
    });
    expect(request.request.headers.get('Authorization')).toBe(`Bearer ${token}`);
    request.flush(null);

    expect(service.currentUser()?.login).toBe('new-person');
    service.checkAuth().subscribe();
    expect(service.currentUser()?.login).toBe('new-person');
  });

  it('changes the password through the separate profile endpoint', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', token);

    service.changePassword({ OldPassword: 'Password1!', NewPassword: 'NewPassword2!' }).subscribe();
    const request = httpTesting.expectOne('/api/profile/newpassword');
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ OldPassword: 'Password1!', NewPassword: 'NewPassword2!' });
    expect(request.request.headers.get('Authorization')).toBe(`Bearer ${token}`);
    request.flush(null);
  });

  it('deletes the current account and clears its session', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', token);
    service.checkAuth().subscribe();

    service.deleteAccount({ Email: 'person@example.com', Password: 'Password1!' }).subscribe();
    const request = httpTesting.expectOne('/api/profile/delete');
    expect(request.request.method).toBe('DELETE');
    expect(request.request.body).toEqual({ Email: 'person@example.com', Password: 'Password1!' });
    request.flush(null);

    expect(service.currentUser()).toBeNull();
    expect(localStorage.getItem('movies.auth.token')).toBeNull();
  });

  it('adds the bearer token to API requests', () => {
    const token = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      role: 'User',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', token);

    TestBed.inject(HttpClient).get('/api/movies/view').subscribe();
    const request = httpTesting.expectOne('/api/movies/view');

    expect(request.request.headers.get('Authorization')).toBe(`Bearer ${token}`);
    request.flush([]);
  });

  it('refreshes and retries a protected API request once after an unauthorized response', () => {
    const expiredToken = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) - 1
    });
    const refreshedToken = createToken({
      sub: 'user-id',
      login: 'person',
      email: 'person@example.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    localStorage.setItem('movies.auth.token', expiredToken);
    localStorage.setItem('movies.auth.refresh-token', 'old-refresh-token');

    TestBed.inject(HttpClient).get('/api/movies/view').subscribe();
    const originalRequest = httpTesting.expectOne('/api/movies/view');
    expect(originalRequest.request.headers.get('Authorization')).toBe(`Bearer ${expiredToken}`);
    originalRequest.flush(null, { status: 401, statusText: 'Unauthorized' });

    const refreshRequest = httpTesting.expectOne('/api/auth/refresh-token');
    expect(refreshRequest.request.body).toEqual({ refreshToken: 'old-refresh-token' });
    refreshRequest.flush({ token: refreshedToken, refreshToken: 'rotated-refresh-token' });

    const retriedRequest = httpTesting.expectOne('/api/movies/view');
    expect(retriedRequest.request.headers.get('Authorization')).toBe(`Bearer ${refreshedToken}`);
    retriedRequest.flush([]);

    expect(localStorage.getItem('movies.auth.refresh-token')).toBe('rotated-refresh-token');
  });

  it('sends the refresh token when logging out and clears the local session', () => {
    localStorage.setItem('movies.auth.token', 'access-token');
    localStorage.setItem('movies.auth.refresh-token', 'refresh-token');

    service.logout().subscribe();
    const request = httpTesting.expectOne('/api/auth/logout');
    expect(request.request.body).toEqual({ refreshToken: 'refresh-token' });
    request.flush(null);

    expect(localStorage.getItem('movies.auth.token')).toBeNull();
    expect(localStorage.getItem('movies.auth.refresh-token')).toBeNull();
  });
});

function createToken(claims: object): string {
  return `header.${btoa(JSON.stringify(claims))}.signature`;
}
