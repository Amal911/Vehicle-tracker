import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthConfig } from './models';

/** Minimal typing for the parts of Google Identity Services we use. */
interface GoogleAccountsId {
  initialize(options: {
    client_id: string;
    callback: (response: { credential: string }) => void;
    ux_mode?: 'popup' | 'redirect';
    auto_select?: boolean;
  }): void;
  renderButton(parent: HTMLElement, options: Record<string, unknown>): void;
  disableAutoSelect(): void;
}

declare global {
  interface Window {
    google?: { accounts: { id: GoogleAccountsId } };
  }
}

const PLACEHOLDER_PREFIX = 'PASTE_YOUR';

@Injectable({ providedIn: 'root' })
export class GoogleIdentityService {
  private readonly http = inject(HttpClient);
  private scriptLoad?: Promise<void>;

  /** Reads the Google Client ID from the API. Returns null if it hasn't been set in appsettings.json yet. */
  async getClientId(): Promise<string | null> {
    const config = await firstValueFrom(this.http.get<AuthConfig>('/api/auth/config'));
    const id = config.googleClientId?.trim();
    return id && !id.startsWith(PLACEHOLDER_PREFIX) ? id : null;
  }

  /** Draws Google's "Continue with Google" button into the element and reports each sign-in credential. */
  async renderButton(element: HTMLElement, clientId: string, onCredential: (credential: string) => void): Promise<void> {
    await this.loadScript();
    const gis = window.google!.accounts.id;
    gis.initialize({
      client_id: clientId,
      callback: (response) => onCredential(response.credential),
      ux_mode: 'popup',
    });
    gis.renderButton(element, {
      type: 'standard',
      theme: 'outline',
      size: 'large',
      text: 'continue_with',
      shape: 'rectangular',
      logo_alignment: 'left',
      width: Math.min(element.clientWidth || 320, 400),
    });
  }

  private loadScript(): Promise<void> {
    this.scriptLoad ??= new Promise<void>((resolve, reject) => {
      if (window.google?.accounts?.id) {
        resolve();
        return;
      }
      const script = document.createElement('script');
      script.src = 'https://accounts.google.com/gsi/client';
      script.async = true;
      script.defer = true;
      script.onload = () => resolve();
      script.onerror = () => {
        this.scriptLoad = undefined;
        reject(new Error('Could not load Google sign-in. Check your internet connection.'));
      };
      document.head.appendChild(script);
    });
    return this.scriptLoad;
  }
}
