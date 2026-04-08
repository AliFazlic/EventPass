import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserService } from '../services/user-service';

export const adminGuard: CanActivateFn = () => {
  const userService = inject(UserService);
  const router = inject(Router);
  
  const isLoggedIn = userService.isLoggedIn();
  const isAdmin = userService.isAdmin();
  
  if (!isLoggedIn) {
    router.navigate(['/auth/login']);
    return false;
  }
  
  if (isAdmin) {
    return true;
  }
  
  // User is logged in but not admin - redirect to home
  router.navigate(['']);
  return false;
};
