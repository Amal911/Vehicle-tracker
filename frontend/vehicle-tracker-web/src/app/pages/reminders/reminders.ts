import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-reminders',
  imports: [RouterLink],
  template: `
    <div class="page">
      <header>
        <h1 class="page-title">Reminders</h1>
        <p class="subtitle">Created automatically from document expiry dates and service schedules.</p>
      </header>
      <section class="card" style="padding: 32px 24px; display: flex; flex-direction: column; gap: 12px; align-items: flex-start">
        <p class="section-title">Coming next</p>
        <p class="subtitle">Reminders appear here once documents and service records are added. Those screens are the next step.</p>
        <a class="btn btn-secondary" routerLink="/">Back to garage</a>
      </section>
    </div>
  `,
})
export class Reminders {}
