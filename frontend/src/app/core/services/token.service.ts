import { Injectable, signal } from '@angular/core';

const ACCESS_TOKEN_KEY = 'aqly.accessToken';

/**
 * Access token kept in memory + sessionStorage (not localStorage) to reduce XSS blast radius;
 * refresh token never touches JS at all — it lives in an HttpOnly cookie set by the API.
 */
@Injectable({ providedIn: 'root' })
export class TokenService {
  readonly accessToken = signal<string | null>(sessionStorage.getItem(ACCESS_TOKEN_KEY));

  setAccessToken(token: string): void {
    sessionStorage.setItem(ACCESS_TOKEN_KEY, token);
    this.accessToken.set(token);
  }

  clear(): void {
    sessionStorage.removeItem(ACCESS_TOKEN_KEY);
    this.accessToken.set(null);
  }
}
