import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/auth.guards';
import { Shell } from './layout/shell';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    title: 'Sign in · Vehicle Tracker',
    loadComponent: () => import('./pages/login/login').then((m) => m.Login),
  },
  {
    path: '',
    component: Shell,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        pathMatch: 'full',
        title: 'Garage · Vehicle Tracker',
        loadComponent: () => import('./pages/garage/garage').then((m) => m.Garage),
      },
      {
        path: 'vehicles/new',
        title: 'Add vehicle · Vehicle Tracker',
        loadComponent: () => import('./pages/vehicle-form/vehicle-form').then((m) => m.VehicleForm),
      },
      {
        path: 'vehicles/:id',
        title: 'Vehicle · Vehicle Tracker',
        loadComponent: () => import('./pages/vehicle-detail/vehicle-detail').then((m) => m.VehicleDetail),
      },
      {
        path: 'vehicles/:id/edit',
        title: 'Edit vehicle · Vehicle Tracker',
        loadComponent: () => import('./pages/vehicle-form/vehicle-form').then((m) => m.VehicleForm),
      },
      {
        path: 'reminders',
        title: 'Reminders · Vehicle Tracker',
        loadComponent: () => import('./pages/reminders/reminders').then((m) => m.Reminders),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
