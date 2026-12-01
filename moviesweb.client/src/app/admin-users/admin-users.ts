import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { AdminUserResponse } from '../../DTOs/user.models';
import { AdminUserPage, AdminUserService } from '../services/admin-user-service';
import { getAuthErrorMessage } from '../services/auth-service';

@Component({
  imports: [CommonModule, FormsModule],
  standalone: true,
  selector: 'app-admin-users',
  styleUrl: './admin-users.css',
  templateUrl: './admin-users.html',
})
export class AdminUsers {
  private readonly adminUserService = inject(AdminUserService);
  readonly currentPage = signal<AdminUserPage | null>(null);
  readonly selectedUser = signal<AdminUserResponse | null>(null);
  readonly selectedUserId = signal<string | null>(null);
  readonly loading = signal(false);
  readonly detailsLoading = signal(false);
  readonly acting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly detailErrorMessage = signal<string | null>(null);
  readonly actionErrorMessage = signal<string | null>(null);
  readonly actionSuccessMessage = signal<string | null>(null);
  readonly pageSize = 10;

  loginFilter = '';
  emailFilter = '';
  roleToAssign: 'Manager' | 'Admin' = 'Manager';

  constructor() {
    this.loadUsers();
  }

  loadUsers(page = 1): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.adminUserService.getUsers({
      login: this.loginFilter.trim(),
      email: this.emailFilter.trim(),
      page,
      pageSize: this.pageSize
    }).subscribe({
      next: (result) => {
        this.currentPage.set(result);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.errorMessage.set(this.errorText(error, 'Could not load users.'));
        this.loading.set(false);
      }
    });
  }

  selectUser(user: AdminUserResponse): void {
    this.actionErrorMessage.set(null);
    this.actionSuccessMessage.set(null);
    this.loadUser(user.id);
  }

  private loadUser(id: string): void {
    this.selectedUserId.set(id);
    this.selectedUser.set(null);
    this.detailsLoading.set(true);
    this.detailErrorMessage.set(null);
    this.adminUserService.getUser(id).subscribe({
      next: (details) => {
        if (this.selectedUserId() !== id) return;
        this.selectedUser.set(details);
        this.detailsLoading.set(false);
      },
      error: (error: unknown) => {
        if (this.selectedUserId() !== id) return;
        this.detailErrorMessage.set(this.errorText(error, 'Could not load user details.'));
        this.detailsLoading.set(false);
      }
    });
  }

  assignRole(): void {
    const user = this.selectedUser();
    if (!user || this.acting()) return;

    this.runAction(
      user.id,
      () => this.adminUserService.assignRole(user.id, this.roleToAssign),
      `${this.roleToAssign} role assigned.`
    );
  }

  removeElevatedRoles(): void {
    const user = this.selectedUser();
    if (!user || this.acting() || !this.hasElevatedRole(user)) return;

    this.runAction(
      user.id,
      () => this.adminUserService.removeRole(user.id),
      'Elevated roles removed. User access restored.'
    );
  }

  hasElevatedRole(user: AdminUserResponse): boolean {
    return user.roles.some((role) => role !== 'User');
  }

  toggleBlock(): void {
    const user = this.selectedUser();
    if (!user || this.acting()) return;

    const blocked = !user.isBlocked;
    this.runAction(
      user.id,
      () => this.adminUserService.setBlocked(user.id, blocked),
      blocked ? 'Account blocked.' : 'Account unblocked.'
    );
  }

  goToPage(page: number): void {
    const pagination = this.currentPage();
    if (!pagination || page < 1 || page > this.pageCount) return;
    this.selectedUser.set(null);
    this.selectedUserId.set(null);
    this.detailsLoading.set(false);
    this.loadUsers(page);
  }

  get pageCount(): number {
    const pagination = this.currentPage();
    return pagination ? Math.max(1, Math.ceil(pagination.totalCount / pagination.pageSize)) : 1;
  }

  private runAction(userId: string, action: () => Observable<void>, success: string): void {
    this.acting.set(true);
    this.actionErrorMessage.set(null);
    this.actionSuccessMessage.set(null);
    action().subscribe({
      next: () => {
        this.actionSuccessMessage.set(success);
        this.loadUsers(this.currentPage()?.page ?? 1);
        this.loadUser(userId);
        this.acting.set(false);
      },
      error: (error: unknown) => {
        this.actionErrorMessage.set(this.errorText(error, 'The user action failed.'));
        this.acting.set(false);
      }
    });
  }

  private errorText(error: unknown, fallback: string): string {
    return error instanceof HttpErrorResponse
      ? getAuthErrorMessage(error, fallback)
      : error instanceof Error ? error.message : fallback;
  }
}
