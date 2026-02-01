import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { LoginDto, RegisterDto, UserDto } from '../models/user.model';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private apiUrl = 'https://localhost:5001/api/account';

  private currentUserSignal = signal<UserDto | null>(null);
  currentUser = this.currentUserSignal.asReadonly();
  isAuthenticated = computed(() => this.currentUserSignal() !== null);

  constructor() {
    this.loadUserFromStorage();
  }

  login(loginDto: LoginDto): Observable<UserDto> {
    return this.http
      .post<UserDto>(`${this.apiUrl}/login`, loginDto, { withCredentials: true })
      .pipe(
        tap((user) => {
          this.setCurrentUser(user);
        }),
      );
  }

  register(registerDto: RegisterDto): Observable<UserDto> {
    return this.http
      .post<UserDto>(`${this.apiUrl}/register`, registerDto, { withCredentials: true })
      .pipe(
        tap((user) => {
          this.setCurrentUser(user);
        }),
      );
  }

  logout(): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/logout`, {}, { withCredentials: true }).pipe(
      tap(() => {
        this.clearCurrentUser();
        this.router.navigate(['/login']);
      }),
    );
  }

  refreshToken(): Observable<UserDto> {
    return this.http
      .post<UserDto>(`${this.apiUrl}/refresh-token`, {}, { withCredentials: true })
      .pipe(
        tap((user) => {
          this.setCurrentUser(user);
        }),
      );
  }

  private setCurrentUser(user: UserDto): void {
    localStorage.setItem('user', JSON.stringify(user));
    this.currentUserSignal.set(user);
  }

  private clearCurrentUser(): void {
    localStorage.removeItem('user');
    this.currentUserSignal.set(null);
  }

  private loadUserFromStorage(): void {
    const userJson = localStorage.getItem('user');
    if (userJson) {
      const user = JSON.parse(userJson) as UserDto;
      this.currentUserSignal.set(user);
    }
  }
}
