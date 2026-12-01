import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { AdminUserResponse } from '../../DTOs/user.models';

export interface AdminUserPage {
  users: AdminUserResponse[];
  totalCount: number;
  page: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class AdminUserService {
  private readonly apiUrl = '/api/users';
  private readonly http = inject(HttpClient);

  getUsers(filters: { login?: string; email?: string; page: number; pageSize: number }): Observable<AdminUserPage> {
    let params = new HttpParams()
      .set('page', filters.page)
      .set('pageSize', filters.pageSize);
    if (filters.login) params = params.set('login', filters.login);
    if (filters.email) params = params.set('email', filters.email);

    return this.http.get<AdminUserResponse[]>(`${this.apiUrl}/users`, {
      params,
      observe: 'response'
    }).pipe(map((response) => this.toPage(response)));
  }

  getUser(id: string): Observable<AdminUserResponse> {
    return this.http.get<AdminUserResponse>(`${this.apiUrl}/${encodeURIComponent(id)}`);
  }

  assignRole(id: string, role: 'Manager' | 'Admin'): Observable<void> {
    const params = new HttpParams().set('id', id).set('role', role);
    return this.http.put<void>(`${this.apiUrl}/role`, null, { params });
  }

  removeRole(id: string): Observable<void> {
    const params = new HttpParams().set('id', id);
    return this.http.put<void>(`${this.apiUrl}/roleRemove`, null, { params });
  }

  setBlocked(id: string, blocked: boolean): Observable<void> {
    const params = new HttpParams().set('id', id);
    const action = blocked ? 'block' : 'unblock';
    return this.http.put<void>(`${this.apiUrl}/${action}`, null, { params });
  }

  private toPage(response: HttpResponse<AdminUserResponse[]>): AdminUserPage {
    const rawMetadata = response.headers.get('X-Pagination');
    if (!rawMetadata) throw new Error('The users response did not include pagination metadata.');

    const metadata: unknown = JSON.parse(rawMetadata);
    if (typeof metadata !== 'object' || metadata === null) {
      throw new Error('The users response included invalid pagination metadata.');
    }

    const values = metadata as Record<string, unknown>;
    const totalCount = values['totalCount'] ?? values['TotalCount'];
    const page = values['page'] ?? values['Page'];
    const pageSize = values['pageSize'] ?? values['PageSize'];
    if (
      typeof totalCount !== 'number' ||
      typeof page !== 'number' ||
      typeof pageSize !== 'number' ||
      !Array.isArray(response.body)
    ) {
      throw new Error('The users response included invalid pagination metadata.');
    }

    return { users: response.body, totalCount, page, pageSize };
  }
}
