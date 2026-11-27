import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProblemDetails, Vehicle, VehicleRequest, VehicleSummary } from './models';

@Injectable({ providedIn: 'root' })
export class VehiclesService {
  private readonly http = inject(HttpClient);

  list(): Observable<VehicleSummary[]> {
    return this.http.get<VehicleSummary[]>('/api/vehicles');
  }

  get(id: string): Observable<Vehicle> {
    return this.http.get<Vehicle>(`/api/vehicles/${id}`);
  }

  create(request: VehicleRequest): Observable<Vehicle> {
    return this.http.post<Vehicle>('/api/vehicles', request);
  }

  update(id: string, request: VehicleRequest): Observable<Vehicle> {
    return this.http.put<Vehicle>(`/api/vehicles/${id}`, request);
  }

  archive(id: string): Observable<void> {
    return this.http.delete<void>(`/api/vehicles/${id}`);
  }
}

/** Turns an API error into one sentence a person can act on. */
export function describeError(error: unknown, fallback = 'Something went wrong. Please try again.'): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      return 'Cannot reach the server. Is the API running (dotnet run)?';
    }
    const problem = error.error as ProblemDetails | null;
    const firstFieldError = problem?.errors ? Object.values(problem.errors)[0]?.[0] : undefined;
    return firstFieldError ?? problem?.title ?? fallback;
  }
  return fallback;
}
