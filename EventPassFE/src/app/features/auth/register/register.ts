import { Component, inject, ViewChild } from '@angular/core';
import {
  FormControl,
  FormGroup,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { registerUserDto } from '../../../core/dtos/auth/register-user.dto';
import { UserService } from '../../../core/services/user-service';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { ReCaptcha2Component, NgxCaptchaModule } from 'ngx-captcha';

@Component({
  selector: 'app-register',
  templateUrl: './register.html',
  styleUrls: ['./register.css'],
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDividerModule,
    MatSnackBarModule,
    NgxCaptchaModule
  ],
})
export class RegisterComponent {
  @ViewChild('captchaElem') captchaElem!: ReCaptcha2Component;

  private userService = inject(UserService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  siteKey = '6LfFoEMsAAAAAIJMusHjZd37jYmPyNLq8mNACJhD';
  captchaToken = '';
  hidePassword = true;
  hideConfirmPassword = true;
  isSubmitting = false;

  registerForm = new FormGroup({
    firstName: new FormControl('', Validators.required),
    lastName: new FormControl('', Validators.required),
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required, Validators.minLength(8)]),
    confirmPassword: new FormControl('', Validators.required),
    recaptcha: new FormControl('', Validators.required)
  });

  passwordValid = true;

  handleSuccess(token: string) {
    this.captchaToken = token;
    this.registerForm.patchValue({ recaptcha: token });
  }

  handleError() {
    this.captchaToken = '';
    this.registerForm.patchValue({ recaptcha: '' });
  }

  handleExpire() {
    this.captchaToken = '';
    this.registerForm.patchValue({ recaptcha: '' });
  }

  isStrongPassword(password: string): boolean {
    const hasUpperCase = /[A-Z]/;
    const hasSpecialChar = /[! @#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]/;
    return hasUpperCase.test(password) && hasSpecialChar.test(password);
  }

  registerUser() {
    Object.keys(this.registerForm.controls).forEach(key => {
      this.registerForm.get(key)?.markAsTouched();
    });

    if (this.registerForm.invalid || this.isSubmitting) {
      return;
    }

    const user: registerUserDto = {
      Name: this.registerForm.controls.firstName.value || '',
      Surname: this.registerForm.controls.lastName.value || '',
      Email: this.registerForm.controls.email.value || '',
      Password: this.registerForm.controls.password.value || '',
      RecaptchaToken: this.captchaToken
    };

    this.passwordValid = this.isStrongPassword(user.Password);
    if (!this.passwordValid) {
      return;
    }

    this.isSubmitting = true;
    this.userService.registerUser(user).subscribe({
      next: () => {
        this.isSubmitting = false;
        this.snackBar.open('Registration successful.', 'OK', { duration: 2500, verticalPosition: 'top' });
        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        this.isSubmitting = false;

        const serverMessage = err?.error?.Message || err?.error?.message;
        if (serverMessage) {
          this.snackBar.open(serverMessage, 'OK', { duration: 4000, verticalPosition: 'top' });
        } else {
          this.snackBar.open('Something went wrong. Please try again.', 'OK', {
            duration: 3500,
            verticalPosition: 'top'
          });
        }

        if (this.captchaElem) {
          this.captchaElem.resetCaptcha();
        }
      },
    });
  }
}

