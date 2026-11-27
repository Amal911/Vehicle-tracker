import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthResponse, User } from './models';

/**
 * Holds the signed-in session.
 * The access token is kept in memory only; the refresh token is an httpOnly cookie set by the API,
 * so a page reload restores the session by calling /api/auth/refresh.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private accessToken: string | null = null;
  private refreshInFlight: Promise<boolean> | null = null;

  readonly user = signal<User | null>(null);
  readonly isSignedIn = computed(() => this.user() !== null);

  get token(): string | null {
    return this.accessToken;
  }

  async signInWithGoogle(credential: string): Promise<void> {
    const response = await firstValueFrom(this.http.post<AuthResponse>('/api/auth/google', { credential }));
    this.setSession(response);
  }

  /** Tries to restore or renew the session from the refresh cookie. Concurrent callers share one request. */
  tryRefresh(): Promise<boolean> {
    this.refreshInFlight ??= firstValueFrom(this.http.post<AuthResponse>('/api/auth/refresh', {}))
      .then((response) => {
        this.setSession(response);
        return true;
      })
      .catch(() => {
        this.clearSession();
        return false;
      })
      .finally(() => {
        this.refreshInFlight = null;
      });

    return this.refreshInFlight;
  }

  async signOut(): Promise<void> {
    try {
      await firstValueFrom(this.http.post('/api/auth/logout', {}));
    } catch {
      // Signing out locally is enough if the server can't be reached.
    }
    this.clearSession();
    window.google?.accounts.id.disableAutoSelect();
    await this.router.navigateByUrl('/login');
  }

  /** Called when the API rejects the session for good: clear it and go to the sign-in page. */
  async sessionExpired(): Promise<void> {
    this.clearSession();
    await this.router.navigateByUrl('/login');
  }

  private setSession(response: AuthResponse): void {
    this.accessToken = response.accessToken;
    this.user.set(response.user);
  }

  private clearSession(): void {
    this.accessToken = null;
    this.user.set(null);
  }
}
