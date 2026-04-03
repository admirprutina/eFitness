import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { MainLayoutComponent } from '../layout/main-layout/main-layout.component';
import { AuthGuard } from '../../core/guards/auth.guard';
import { AdminRoleGuard } from '../../core/guards/admin-role.guard';
import { AdminTrainerAssignmentsComponent } from './trainer-assignments/trainer-assignments.component';
import { AdminTrainerMembersComponent } from './trainer-assignments/trainer-members/trainer-members.component';
import { AdminDashboardComponent } from './admin-dashboard/admin-dashboard.component';
import { AdminAnalyticsComponent } from './admin-analytics/admin-analytics.component';

import { AdminProductsComponent } from './products/pages/products/products.component';
import { AdminProductCreateComponent } from './products/pages/product-create/product-create.component';
import { AdminProductEditComponent } from './products/pages/product-edit/product-edit.component';
import { AdminProductImagesComponent } from './products/pages/product-images/product-images.component';
import { AdminSubscriptionActivitiesComponent } from './subscription-activities/subscription-activities.component';

const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },

      {
        path: 'dashboard',
        canActivate: [AuthGuard],
        component: AdminDashboardComponent,
      },

      {
        path: 'analytics',
        canActivate: [AuthGuard, AdminRoleGuard],
        component: AdminAnalyticsComponent,
      },

      {
        path: 'trainer-assignments',
        canActivate: [AuthGuard, AdminRoleGuard],
        component: AdminTrainerAssignmentsComponent,
      },

      {
        path: 'trainer-assignments/:trainerId/members',
        canActivate: [AuthGuard, AdminRoleGuard],
        component: AdminTrainerMembersComponent,
      },

      {
        path: 'products',
        canActivate: [AuthGuard],
        component: AdminProductsComponent,
      },
      {
        path: 'products/new',
        canActivate: [AuthGuard],
        component: AdminProductCreateComponent,
      },
      {
        path: 'products/:id/edit',
        canActivate: [AuthGuard],
        component: AdminProductEditComponent,
      },
      {
        path: 'products/:id/images',
        canActivate: [AuthGuard],
        component: AdminProductImagesComponent,
      },

      {
        path: 'notifications',
        canActivate: [AuthGuard],
        loadChildren: () =>
          import('../notifications/notifications-module').then(
            (m) => m.NotificationsModule
          ),
      },

      {
        path: 'profile',
        canActivate: [AuthGuard],
        loadChildren: () =>
          import('../profile/profile.module').then((m) => m.ProfileModule),
      },

      {
        path: 'support',
        canActivate: [AuthGuard, AdminRoleGuard],
        loadChildren: () =>
          import('../support/support-module').then((m) => m.SupportModule),
      },

      {
        path: 'subscription-activities',
        canActivate: [AuthGuard, AdminRoleGuard],
        component: AdminSubscriptionActivitiesComponent,
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
