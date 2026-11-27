import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Icon } from '../../core/icon';
import { FUEL_TYPES, FuelType, Vehicle, VehicleRequest, VehicleType } from '../../core/models';
import { describeError, VehiclesService } from '../../core/vehicles.service';

/** Add a vehicle (/vehicles/new) or edit one (/vehicles/:id/edit). */
@Component({
  selector: 'app-vehicle-form',
  imports: [ReactiveFormsModule, RouterLink, Icon],
  templateUrl: './vehicle-form.html',
  styleUrl: './vehicle-form.scss',
})
export class VehicleForm implements OnInit {
  private readonly vehiclesApi = inject(VehiclesService);
  private readonly router = inject(Router);

  /** Route parameter, present only when editing. */
  readonly id = input<string>();

  protected readonly isEdit = computed(() => !!this.id());
  protected readonly fuelTypes = FUEL_TYPES;
  protected readonly vehicleTypes: VehicleType[] = ['Car', 'Bike'];
  protected readonly maxYear = new Date().getFullYear() + 1;

  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);

  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly selectedType = signal<VehicleType>('Car');

  protected readonly form = this.fb.group({
    vehicleType: this.fb.control<VehicleType>('Car'),
    make: ['', [Validators.required, Validators.maxLength(60)]],
    model: ['', [Validators.required, Validators.maxLength(60)]],
    variant: ['', [Validators.maxLength(100)]],
    year: this.fb.control<number | null>(null, [Validators.min(1950), Validators.max(2100)]),
    color: ['', [Validators.maxLength(40)]],
    registrationNumber: ['', [Validators.required, Validators.maxLength(20)]],
    vin: ['', [Validators.maxLength(30)]],
    engineNumber: ['', [Validators.maxLength(30)]],
    fuelType: this.fb.control<FuelType>('Petrol'),
    currentOdometer: this.fb.control<number | null>(0, [Validators.required, Validators.min(0)]),
    purchaseDate: [''],
    purchasePrice: this.fb.control<number | null>(null, [Validators.min(0)]),
  });

  protected readonly makeHint = computed(() => (this.selectedType() === 'Bike' ? 'e.g. Royal Enfield' : 'e.g. Hyundai'));
  protected readonly modelHint = computed(() => (this.selectedType() === 'Bike' ? 'e.g. Classic 350' : 'e.g. Creta'));

  constructor() {
    this.form.controls.vehicleType.valueChanges.subscribe((type) => this.selectedType.set(type));
  }

  ngOnInit(): void {
    const id = this.id();
    if (!id) return;

    this.loading.set(true);
    this.vehiclesApi.get(id).subscribe({
      next: (vehicle) => {
        this.fill(vehicle);
        this.selectedType.set(vehicle.vehicleType);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(describeError(err, 'Could not load this vehicle.'));
      },
    });
  }

  protected showError(name: string): boolean {
    const control = this.form.get(name);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const request: VehicleRequest = {
      vehicleType: v.vehicleType,
      make: v.make.trim(),
      model: v.model.trim(),
      variant: blankToNull(v.variant),
      year: v.year,
      registrationNumber: v.registrationNumber.trim(),
      vin: blankToNull(v.vin),
      engineNumber: blankToNull(v.engineNumber),
      fuelType: v.fuelType,
      color: blankToNull(v.color),
      purchaseDate: blankToNull(v.purchaseDate),
      purchasePrice: v.purchasePrice,
      currentOdometer: v.currentOdometer ?? 0,
    };

    const id = this.id();
    const save = id ? this.vehiclesApi.update(id, request) : this.vehiclesApi.create(request);

    this.saving.set(true);
    this.error.set(null);
    save.subscribe({
      next: (vehicle) => void this.router.navigate(['/vehicles', vehicle.id]),
      error: (err) => {
        this.saving.set(false);
        this.error.set(describeError(err, 'Could not save the vehicle.'));
      },
    });
  }

  private fill(v: Vehicle): void {
    this.form.setValue({
      vehicleType: v.vehicleType,
      make: v.make,
      model: v.model,
      variant: v.variant ?? '',
      year: v.year,
      color: v.color ?? '',
      registrationNumber: v.registrationNumber,
      vin: v.vin ?? '',
      engineNumber: v.engineNumber ?? '',
      fuelType: v.fuelType,
      currentOdometer: v.currentOdometer,
      purchaseDate: v.purchaseDate ?? '',
      purchasePrice: v.purchasePrice,
    });
  }
}

function blankToNull(value: string): string | null {
  const trimmed = value.trim();
  return trimmed ? trimmed : null;
}
