import { Routes } from '@angular/router';

export const IDEAS_ROUTES: Routes = [
  { path: '', loadComponent: () => import('./placeholder.component').then((m) => m.PlaceholderComponent) }
];
