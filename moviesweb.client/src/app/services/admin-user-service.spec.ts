import { HttpHeaders, provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AdminUserService } from './admin-user-service';

describe('AdminUserService', () => {
  let service: AdminUserService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(AdminUserService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('loads a filtered page with user pagination metadata', () => {
    service.getUsers({ login: 'sam', email: 'example.com', page: 2, pageSize: 10 }).subscribe((page) => {
      expect(page.totalCount).toBe(11);
      expect(page.page).toBe(2);
      expect(page.pageSize).toBe(10);
      expect(page.users[0].roles).toEqual(['Manager']);
    });

    const request = httpTesting.expectOne((req) => req.url === '/api/users/users');
    expect(request.request.params.get('login')).toBe('sam');
    expect(request.request.params.get('email')).toBe('example.com');
    expect(request.request.params.get('page')).toBe('2');
    expect(request.request.params.get('pageSize')).toBe('10');
    request.flush([{
      id: 'user-id',
      login: 'sam',
      userName: 'Sam',
      surname: 'Example',
      email: 'sam@example.com',
      city: null,
      favouriteGenre: null,
      roles: ['Manager'],
      isBlocked: false
    }], {
      headers: new HttpHeaders({
        'X-Pagination': JSON.stringify({ totalCount: 11, Page: 2, PageSize: 10 })
      })
    });
  });

  it('sends role and account access updates using the API query contract', () => {
    service.assignRole('user-id', 'Admin').subscribe();
    const roleRequest = httpTesting.expectOne((req) => req.url === '/api/users/role');
    expect(roleRequest.request.method).toBe('PUT');
    expect(roleRequest.request.params.get('id')).toBe('user-id');
    expect(roleRequest.request.params.get('role')).toBe('Admin');
    roleRequest.flush(null);

    service.removeRole('user-id').subscribe();
    const removeRoleRequest = httpTesting.expectOne((req) => req.url === '/api/users/roleRemove');
    expect(removeRoleRequest.request.method).toBe('PUT');
    expect(removeRoleRequest.request.params.get('id')).toBe('user-id');
    removeRoleRequest.flush(null);

    service.setBlocked('user-id', true).subscribe();
    const blockRequest = httpTesting.expectOne((req) => req.url === '/api/users/block');
    expect(blockRequest.request.method).toBe('PUT');
    expect(blockRequest.request.params.get('id')).toBe('user-id');
    blockRequest.flush(null);
  });
});
