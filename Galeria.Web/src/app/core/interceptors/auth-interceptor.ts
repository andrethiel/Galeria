import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../environments/environments';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const isApiRequest = req.url.startsWith(environment.apiUrl);
  const token = isApiRequest ? auth.obterToken() : null;

  const request = req.clone({
    withCredentials: isApiRequest,
    setHeaders: token ? { Authorization: `Bearer ${token}` } : {},
  });

  return next(request).pipe(
    catchError((error) => {
      if (error.status === 401 && isApiRequest && !req.url.endsWith('/Login')) {
        auth.limparSessao();
        void router.navigate(['/login']);
      }
      return throwError(() => error);
    }),
  );
};
