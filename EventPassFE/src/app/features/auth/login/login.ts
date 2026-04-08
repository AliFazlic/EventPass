import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { Router, RouterModule } from '@angular/router';
import { loginUserDto } from '../../../core/dtos/auth/login-user.dto';
import { UserService } from '../../../core/services/user-service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatSnackBarModule } from '@angular/material/snack-bar';

import {
  ReactiveFormsModule,
  FormsModule,
  FormControl,
  FormGroup,
  Validators,
} from '@angular/forms';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDividerModule,
    MatSnackBarModule,
    ReactiveFormsModule,
    FormsModule,
  ],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class LoginComponent {
  hidePassword: boolean = true;
  isSubmitting = false;
  userService = inject(UserService);
  snackBar = inject(MatSnackBar);
  router = inject(Router);
  loginForm = new FormGroup({
    email: new FormControl('', { validators: Validators.required }),
    password: new FormControl('', { validators: Validators.required }),
  });
  Login() {
    if (this.loginForm.invalid || this.isSubmitting) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const loginRequest: loginUserDto = {
      email: this.loginForm.controls.email.value || ' ',
      password: this.loginForm.controls.password.value || ' ',
    };
    this.isSubmitting = true;
    this.userService.loginUser(loginRequest).subscribe({
      next: (response) => {
        this.isSubmitting = false;
        this.userService.setAuthProperties(response);
        
        // Redirect based on role
        if (this.userService.isAdmin()) {
          this.router.navigate(['/admin/dashboard']);
        } else {
          this.router.navigate(['']);
        }
      },
      error: (er) => {
        this.isSubmitting = false;
        if (er.status === 429) {
          this.snackBar.open(
            'Too many login attempts. Please wait a minute and try again.',
            'OK',
            {
              duration: 4000,
              verticalPosition: 'top',
            }
          );
        } else if (er.status === 401) {
          this.snackBar.open(
            'Invalid email or password.',
            'OK',
            {
              duration: 3000,
              verticalPosition: 'top',
            }
          );
        } else {
          this.snackBar.open(
            'Something went wrong. Please try again.',
            'OK',
            {
              duration: 3000,
              verticalPosition: 'top',
            }
          );
        }
      }

    });
  }
}
