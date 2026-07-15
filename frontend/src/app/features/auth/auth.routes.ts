import { Routes } from '@angular/router';

// Login/Register components land with the Auth feature (Phase 1). Placeholder keeps routing valid.
export const AUTH_ROUTES: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: 'login', loadComponent: () => import('./placeholder.component').then((m) => m.PlaceholderComponent) },
  { path: 'register', loadComponent: () => import('./placeholder.component').then((m) => m.PlaceholderComponent) }
];
