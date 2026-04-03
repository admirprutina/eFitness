import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SupportRequestsComponent } from './member-trainer/support-requests/support-requests.component';
import { CreateSupportRequestComponent } from './member-trainer/create-support-request/create-support-request.component';
import { SupportRequestDetailsComponent } from './member-trainer/support-request-details/support-request-details.component';
import { SupportRequestsManagementComponent } from './admin/support-requests-management/support-requests-management.component';
import { SupportRequestManagementDetailsComponent } from './admin/support-request-management-details/support-request-management-details.component';

const routes: Routes = [
  {
    path: 'management',
    component: SupportRequestsManagementComponent
  },
  {
    path: 'management/:id',
    component: SupportRequestManagementDetailsComponent
  },
  {
    path: '',
    component: SupportRequestsComponent
  },
  {
    path: 'create',
    component: CreateSupportRequestComponent
  },
  {
    path: ':id',
    component: SupportRequestDetailsComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class SupportRoutingModule {}