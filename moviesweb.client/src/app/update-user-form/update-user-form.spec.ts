import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from '../services/auth-service';
import { UpdateUserForm } from './update-user-form';

describe('UpdateUserForm', () => {
  let component: UpdateUserForm;
  let fixture: ComponentFixture<UpdateUserForm>;
  let httpTesting: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UpdateUserForm],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    TestBed.inject(AuthService).currentUser.set({
      id: 'user-id',
      login: 'person',
      email: 'person@example.com',
      roles: ['User'],
      permissions: []
    });

    fixture = TestBed.createComponent(UpdateUserForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
    httpTesting.expectOne('/api/profile/me').flush({
      id: 'user-id',
      login: 'person',
      email: 'person@example.com',
      userName: 'Person',
      surname: 'Example',
      city: 'Helsinki',
      favouriteGenre: 'Drama'
    });
    await fixture.whenStable();
    expect(component.profileLoading()).toBe(false);
    fixture.detectChanges();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('does not request the account email in the profile update form', () => {
    fixture.detectChanges();

    expect(component.updateForm.contains('Email')).toBe(false);
    expect(fixture.nativeElement.querySelector('input[type="email"]')).toBeNull();
  });

  it('shows all missing required reasons after an invalid submit attempt', () => {
    component.onSubmit();
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent;
    expect(text).toContain('Enter your current password.');
    expect(text).toContain('Enter at least one profile change.');
  });

  it('displays the profile properties returned by the API', () => {
    const text = fixture.nativeElement.textContent;

    expect(text).toContain('person');
    expect(text).toContain('person@example.com');
    expect(text).toContain('Person');
    expect(text).toContain('Example');
    expect(text).toContain('Helsinki');
    expect(text).toContain('Drama');
  });
});
