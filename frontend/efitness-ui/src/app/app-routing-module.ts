import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AuthGuard } from './core/guards/auth.guard';

const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./modules/auth/auth-module').then((m) => m.AuthModule),
  },

  {
    path: 'member',
    canActivate: [AuthGuard],
    loadChildren: () =>
      import('./modules/member/member-module').then((m) => m.MemberModule),
  },

  {
    path: 'admin',
    canActivate: [AuthGuard], 
    loadChildren: () =>
      import('./modules/admin/admin-module').then(m => m.AdminModule),
  },

  {
    path: 'trainer',
    canActivate: [AuthGuard],
    loadChildren: () =>
      import('./modules/trainer/trainer-module').then((m) => m.TrainerModule),
  },

  {
    path: '',
    loadChildren: () =>
      import('./modules/public/public-module').then((m) => m.PublicModule),
  },

  { path: '**', redirectTo: '' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}
