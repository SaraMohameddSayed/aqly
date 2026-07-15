import { Routes } from '@angular/router';

export const DASHBOARD_ROUTES: Routes = [
  { path: '', loadComponent: () => import('./placeholder.component').then((m) => m.PlaceholderComponent) }
];
