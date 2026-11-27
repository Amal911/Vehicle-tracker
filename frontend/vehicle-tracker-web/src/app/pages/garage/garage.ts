import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Icon } from '../../core/icon';
import { VehicleSummary } from '../../core/models';
import { describeError, VehiclesService } from '../../core/vehicles.service';

@Component({
  selector: 'app-garage',
  imports: [RouterLink, Icon, DecimalPipe, CurrencyPipe],
  templateUrl: './garage.html',
  styleUrl: './garage.scss',
})
export class Garage implements OnInit {
  private readonly vehiclesApi = inject(VehiclesService);

  protected readonly vehicles = signal<VehicleSummary[] | null>(null);
  protected readonly error = signal<string | null>(null);

  protected readonly monthTotal = computed(() =>
    (this.vehicles() ?? []).reduce((sum, v) => sum + v.spendThisMonth, 0),
  );
  protected readonly monthName = new Date().toLocaleString('en-IN', { month: 'long' });

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.error.set(null);
    this.vehiclesApi.list().subscribe({
      next: (list) => this.vehicles.set(list),
      error: (err) => this.error.set(describeError(err, 'Could not load your vehicles.')),
    });
  }
}
