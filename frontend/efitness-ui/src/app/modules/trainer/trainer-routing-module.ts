import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainLayoutComponent } from '../layout/main-layout/main-layout.component';
import { TrainerDashboardComponent } from './trainer-dashboard/trainer-dashboard.component';
import { TrainingPlansComponent } from './training-plans/training-plans.component';
import { TrainingPlanCreateComponent } from './training-plans/training-plan-create/training-plan-create.component';
import { TrainingPlanEditComponent } from './training-plans/training-plan-edit/training-plan-edit.component';
import { TrainerMembersComponent } from './trainer-members/trainer-members.component';
import { TrainerMemberDetailsComponent } from './trainer-members/trainer-member-details/trainer-member-details.component';

import { AuthGuard } from '../../core/guards/auth.guard';
import { TrainerMealPlanAssignmentsComponent } from './meal-plan-assignments/meal-plan-assignments.component';

const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },

      {
        path: 'dashboard',
        canActivate: [AuthGuard],
        component: TrainerDashboardComponent,
      },

      {
        path: 'training-plans',
        canActivate: [AuthGuard],
        component: TrainingPlansComponent,
      },

      {
        path: 'training-plans/new',
        canActivate: [AuthGuard],
        component: TrainingPlanCreateComponent,
      },

      {
        path: 'training-plans/:id/edit',
        canActivate: [AuthGuard],
        component: TrainingPlanEditComponent,
      },

      {
        path: 'members',
        canActivate: [AuthGuard],
        component: TrainerMembersComponent,
      },

      {
        path: 'members/:memberId',
        canActivate: [AuthGuard],
        component: TrainerMemberDetailsComponent,
      },

      {
        path: 'meal-plan-assignments',
        canActivate: [AuthGuard],
        component: TrainerMealPlanAssignmentsComponent,
      },

      {
        path: 'messages',
        canActivate: [AuthGuard],
        loadChildren: () =>
          import('../messages/messages.module').then((m) => m.MessagesModule),
      },

      {
        path: 'support',
        canActivate: [AuthGuard],
        loadChildren: () =>
          import('../support/support-module').then((m) => m.SupportModule),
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
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class TrainerRoutingModule {}