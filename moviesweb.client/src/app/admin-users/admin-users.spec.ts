import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AdminUserResponse } from '../../DTOs/user.models';
import { AdminUserService } from '../services/admin-user-service';
import { AdminUsers } from './admin-users';

describe('AdminUsers', () => {
  let fixture: ComponentFixture<AdminUsers>;
  let component: AdminUsers;
  let user: AdminUserResponse;

  beforeEach(async () => {
    user = {
      id: 'user-id',
      login: 'person',
      userName: 'Person',
      surname: 'Example',
      email: 'person@example.com',
      city: null,
      favouriteGenre: null,
      roles: ['User', 'Manager'],
      isBlocked: false
    };

    await TestBed.configureTestingModule({
      imports: [AdminUsers],
      providers: [{
        provide: AdminUserService,
        useValue: {
          getUsers: () => of({ users: [user], totalCount: 1, page: 1, pageSize: 10 }),
          getUser: () => of({ ...user }),
          assignRole: () => of(undefined),
          removeRole: () => {
            user = { ...user, roles: ['User'] };
            return of(undefined);
          },
          setBlocked: () => of(undefined)
        }
      }]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminUsers);
    component = fixture.componentInstance;
    component.selectedUser.set(user);
    fixture.detectChanges();
  });

  it('restores the assign-role button and hides reset for User-only accounts', () => {
    expect(buttonNamed('Already assigned')).toBeTruthy();
    expect(buttonNamed('Reset to User role')).toBeTruthy();

    buttonNamed('Reset to User role')?.click();
    fixture.detectChanges();

    expect(buttonNamed('Assign role')?.disabled).toBe(false);
    expect(buttonNamed('Reset to User role')).toBeNull();
  });

  function buttonNamed(label: string): HTMLButtonElement | null {
    const buttons = fixture.nativeElement.querySelectorAll('button') as NodeListOf<HTMLButtonElement>;
    return Array.from(buttons).find((button) => button.textContent?.trim() === label) ?? null;
  }
});
