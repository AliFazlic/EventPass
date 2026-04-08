import { inject, Injectable } from '@angular/core';
import { registerUserDto } from '../dtos/auth/register-user.dto';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, throwError } from 'rxjs';
import { loginUserDto } from '../dtos/auth/login-user.dto';
import { authResponseDto } from '../dtos/auth/authresponse.dto';
import { currentUserDto } from '../dtos/auth/currentuser.dto';
import { User } from '../models/user.model';
import { finalize } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { refreshTokenDto, refreshTokenRequestDto } from '../dtos/auth/refresh-token.dto';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private httpclient = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/Users`;
  private token = '';
  private role = '';
  private currentUser = new BehaviorSubject<currentUserDto | null>(null);
  currentUser$ = this.currentUser.asObservable();

  setAuthProperties(response: authResponseDto) {
    this.token = response.jwtToken;
    this.role = response.role;
    localStorage.setItem('jwt_token', this.token);
    localStorage.setItem('jwt_role', this.role);
    localStorage.setItem('refresh_token', response.refreshToken);

    this.currentUser.next({
      name: response.name,
      surname: response.surname,
      email: response.email,
    });
  }

  clearAuthState(): void {
    this.token = '';
    this.role = '';
    localStorage.removeItem('jwt_token');
    localStorage.removeItem('jwt_role');
    localStorage.removeItem('refresh_token');
    this.currentUser.next(null);
  }

  logout(): Observable<void> {
    return this.httpclient
      .post<void>(`${this.apiUrl}/logout`, {})
      .pipe(finalize(() => this.clearAuthState()));
  }

  registerUser(user: registerUserDto): Observable<any> {
    return this.httpclient.post(`${this.apiUrl}/register`, user);
  }

  loginUser(user: loginUserDto) {
    return this.httpclient.post<authResponseDto>(`${this.apiUrl}/login`, user);
  }

  refreshSession(): Observable<refreshTokenDto> {
    const storedRefreshToken = localStorage.getItem('refresh_token');
    if (!storedRefreshToken) {
      return throwError(() => new Error('Missing refresh token.'));
    }

    const refreshRequest: refreshTokenRequestDto = {
      refreshToken: storedRefreshToken
    };

    return this.httpclient
      .post<refreshTokenDto>(`${this.apiUrl}/refresh`, refreshRequest)
      .pipe(
        tap((response) => {
          this.token = response.jwtToken;
          localStorage.setItem('jwt_token', response.jwtToken);
          localStorage.setItem('refresh_token', response.refreshToken);
        })
      );
  }

  getAllUsers(): Observable<User[]> {
    return this.httpclient.get<User[]>(this.apiUrl);
  }

  getUserById(id: number): Observable<User> {
    return this.httpclient.get<User>(`${this.apiUrl}/${id}`);
  }

  userExists(email: string): Observable<boolean> {
    return this.httpclient.get<boolean>(`${this.apiUrl}/userExists?email=${email}`);
  }

  updateUser(id: number, user: User): Observable<User> {
    return this.httpclient.put<User>(`${this.apiUrl}/${id}`, user);
  }

  deleteUser(id: number): Observable<any> {
    return this.httpclient.delete<any>(`${this.apiUrl}/${id}`);
  }

  getToken(): string {
    if (this.token) {
      return this.token;
    }

    const storedToken = localStorage.getItem('jwt_token');
    if (storedToken) {
      this.token = storedToken;
    }

    return this.token;
  }

  getRole(): string {
    if (this.role) {
      return this.role;
    }

    const storedRole = localStorage.getItem('jwt_role');
    if (storedRole) {
      this.role = storedRole;
    }

    return this.role;
  }

  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
