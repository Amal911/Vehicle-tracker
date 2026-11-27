import { afterNextRender, Component, ElementRef, inject, signal, viewChild } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { GoogleIdentityService } from '../../core/google-identity.service';
import { Icon } from '../../core/icon';
import { describeError } from '../../core/vehicles.service';

@Component({
  selector: 'app-login',
  imports: [Icon],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly google = inject(GoogleIdentityService);
  private readonly router = inject(Router);

  private readonly buttonHost = viewChild.required<ElementRef<HTMLElement>>('googleButton');

  protected readonly status = signal<'loading' | 'ready' | 'signing-in' | 'not-configured'>('loading');
  protected readonly error = signal<string | null>(null);

  constructor() {
    afterNextRender(() => void this.setUpGoogleButton());
  }

  private async setUpGoogleButton(): Promise<void> {
    try {
      const clientId = await this.google.getClientId();
      if (!clientId) {
        this.status.set('not-configured');
        return;
      }
      await this.google.renderButton(this.buttonHost().nativeElement, clientId, (credential) =>
        void this.onCredential(credential),
      );
      this.status.set('ready');
    } catch (err) {
      this.status.set('ready');
      this.error.set(err instanceof Error ? err.message : describeError(err));
    }
  }

  private async onCredential(credential: string): Promise<void> {
    this.status.set('signing-in');
    this.error.set(null);
    try {
      await this.auth.signInWithGoogle(credential);
      await this.router.navigateByUrl('/');
    } catch (err) {
      this.status.set('ready');
      this.error.set(describeError(err, 'Sign-in failed. Please try again.'));
    }
  }
}
