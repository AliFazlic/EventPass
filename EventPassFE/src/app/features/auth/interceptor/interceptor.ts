import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { UserService } from '../../../core/services/user-service';
import { environment } from '../../../../environments/environment';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const userService = inject(UserService);
  const token = userService.getToken();
  const isApiRequest = req.url.startsWith(environment.apiUrl);
  const refreshEndpoint = `${environment.apiUrl}/api/Users/refresh`;
  const isRefreshRequest = req.url === refreshEndpoint;

  if (token && isApiRequest && !isRefreshRequest) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const hasRefreshToken = !!localStorage.getItem('refresh_token');
      const shouldTryRefresh =
        isApiRequest &&
        !isRefreshRequest &&
        error.status === 401 &&
        hasRefreshToken;

      if (!shouldTryRefresh) {
        return throwError(() => error);
      }

      return userService.refreshSession().pipe(
        switchMap((tokenResponse) => {
          const retryRequest = req.clone({
            setHeaders: {
              Authorization: `Bearer ${tokenResponse.jwtToken}`
            }
          });

          return next(retryRequest);
        }),
        catchError((refreshError) => {
          userService.clearAuthState();
          return throwError(() => refreshError);
        })
      );
    })
  );
};
