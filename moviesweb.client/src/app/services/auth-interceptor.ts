import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from './auth-service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const authService = inject(AuthService);
  const isApiRequest = request.url.startsWith('/api/');
  const isAuthRequest = request.url.startsWith('/api/auth/');
  const token = authService.getAccessToken();
  const authenticatedRequest = token && isApiRequest && !isAuthRequest
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : request;

  return next(authenticatedRequest).pipe(
    catchError((error: unknown) => {
      if (!isApiRequest || isAuthRequest || !(error instanceof HttpErrorResponse) || error.status !== 401) {
        return throwError(() => error);
      }

      if (!authService.hasRefreshToken()) {
        authService.clearSession();
        return throwError(() => error);
      }

      return authService.refreshSession().pipe(
        switchMap(({ token: refreshedToken }) => next(request.clone({
          setHeaders: { Authorization: `Bearer ${refreshedToken}` }
        }))),
        catchError((refreshError: unknown) => {
          if (refreshError instanceof HttpErrorResponse &&
              (refreshError.status === 400 || refreshError.status === 401)) {
            authService.clearSession();
          }
          return throwError(() => refreshError);
        })
      );
    })
  );
};
