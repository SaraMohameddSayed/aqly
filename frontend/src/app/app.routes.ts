import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

// Every feature is lazy-loaded — the initial bundle stays small as the app grows toward
// the AI-powered features on the roadmap (semantic search, mind map, chat-with-knowledge, etc).
export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then((m) => m.AUTH_ROUTES)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadChildren: () => import('./features/dashboard/dashboard.routes').then((m) => m.DASHBOARD_ROUTES)
  },
  {
    path: 'ideas',
    canActivate: [authGuard],
    loadChildren: () => import('./features/ideas/ideas.routes').then((m) => m.IDEAS_ROUTES)
  },
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  { path: '**', redirectTo: 'dashboard' }
];
