import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Icon } from '../../core/icon';
import { Vehicle } from '../../core/models';
import { describeError, VehiclesService } from '../../core/vehicles.service';

type Tab = 'overview' | 'service' | 'fuel' | 'documents' | 'expenses' | 'reminders';

@Component({
  selector: 'app-vehicle-detail',
  imports: [RouterLink, Icon, DecimalPipe, CurrencyPipe, DatePipe],
  templateUrl: './vehicle-detail.html',
  styleUrl: './vehicle-detail.scss',
})
export class VehicleDetail implements OnInit {
  private readonly vehiclesApi = inject(VehiclesService);
  private readonly router = inject(Router);

  /** Route parameter. */
  readonly id = input.required<string>();

  protected readonly vehicle = signal<Vehicle | null>(null);
  protected readonly error = signal<string | null>(null);
  protected readonly removing = signal(false);
  protected readonly tab = signal<Tab>('overview');

  protected readonly tabs: { id: Tab; label: string }[] = [
    { id: 'overview', label: 'Overview' },
    { id: 'service', label: 'Service' },
    { id: 'fuel', label: 'Fuel' },
    { id: 'documents', label: 'Documents' },
    { id: 'expenses', label: 'Expenses' },
    { id: 'reminders', label: 'Reminders' },
  ];

  protected readonly title = computed(() => {
    const v = this.vehicle();
    return v ? `${v.make} ${v.model}${v.variant ? ' ' + v.variant : ''}` : '';
  });

  ngOnInit(): void {
    this.vehiclesApi.get(this.id()).subscribe({
      next: (v) => this.vehicle.set(v),
      error: (err) => this.error.set(describeError(err, 'Could not load this vehicle.')),
    });
  }

  protected remove(): void {
    const v = this.vehicle();
    if (!v || !confirm(`Remove ${this.title()} (${v.registrationNumber}) from your garage? Its history is kept.`)) {
      return;
    }
    this.removing.set(true);
    this.vehiclesApi.archive(v.id).subscribe({
      next: () => void this.router.navigateByUrl('/'),
      error: (err) => {
        this.removing.set(false);
        this.error.set(describeError(err, 'Could not remove the vehicle.'));
      },
    });
  }
}
