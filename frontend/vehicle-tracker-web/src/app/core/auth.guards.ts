import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

/** Pages that need a signed-in user. On a fresh page load, the session is restored from the refresh cookie. */
export const authGuard: CanActivateFn = async () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isSignedIn() || (await auth.tryRefresh())) {
    return true;
  }
  return router.createUrlTree(['/login']);
};

/** The sign-in page: skip it if the user is already signed in. */
export const guestGuard: CanActivateFn = async () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isSignedIn() || (await auth.tryRefresh())) {
    return router.createUrlTree(['/']);
  }
  return true;
};
