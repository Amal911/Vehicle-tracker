export type VehicleType = 'Car' | 'Bike';
export type FuelType = 'Petrol' | 'Diesel' | 'CNG' | 'Electric' | 'Hybrid';

export const FUEL_TYPES: FuelType[] = ['Petrol', 'Diesel', 'CNG', 'Electric', 'Hybrid'];

export interface User {
  id: string;
  email: string;
  name: string;
  pictureUrl: string | null;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user: User;
}

export interface AuthConfig {
  googleClientId: string;
}

export interface VehicleSummary {
  id: string;
  vehicleType: VehicleType;
  make: string;
  model: string;
  variant: string | null;
  year: number | null;
  registrationNumber: string;
  fuelType: FuelType;
  color: string | null;
  currentOdometer: number;
  photoPath: string | null;
  averageMileage: number | null;
  mileageUnit: string;
  spendThisMonth: number;
}

export interface Vehicle {
  id: string;
  vehicleType: VehicleType;
  make: string;
  model: string;
  variant: string | null;
  year: number | null;
  registrationNumber: string;
  vin: string | null;
  engineNumber: string | null;
  fuelType: FuelType;
  color: string | null;
  purchaseDate: string | null; // yyyy-MM-dd
  purchasePrice: number | null;
  currentOdometer: number;
  photoPath: string | null;
  averageMileage: number | null;
  mileageUnit: string;
  createdAt: string;
  updatedAt: string;
}

export interface VehicleRequest {
  vehicleType: VehicleType;
  make: string;
  model: string;
  variant: string | null;
  year: number | null;
  registrationNumber: string;
  vin: string | null;
  engineNumber: string | null;
  fuelType: FuelType;
  color: string | null;
  purchaseDate: string | null;
  purchasePrice: number | null;
  currentOdometer: number;
}

/** Shape of ASP.NET Core error responses (ProblemDetails / validation problems). */
export interface ProblemDetails {
  title?: string;
  errors?: Record<string, string[]>;
}
