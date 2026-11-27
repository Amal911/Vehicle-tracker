import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, from, switchMap, throwError } from 'rxjs';
import { AuthService } from './auth.service';

/** Adds the access token to API calls and, when it has expired, renews it once and retries. */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);

  if (!req.url.startsWith('/api/') || req.url.startsWith('/api/auth/')) {
    return next(req);
  }

  const withToken = (request: HttpRequest<unknown>) =>
    auth.token ? request.clone({ setHeaders: { Authorization: `Bearer ${auth.token}` } }) : request;

  return next(withToken(req)).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || error.status !== 401) {
        return throwError(() => error);
      }

      return from(auth.tryRefresh()).pipe(
        switchMap((renewed) => {
          if (renewed) {
            return next(withToken(req));
          }
          void auth.sessionExpired();
          return throwError(() => error);
        }),
      );
    }),
  );
};
