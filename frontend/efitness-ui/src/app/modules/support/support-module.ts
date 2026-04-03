import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SharedModule } from '../shared/shared-module';
import { SupportRoutingModule } from './support-routing.module';
import { SupportRequestsComponent } from './member-trainer/support-requests/support-requests.component';
import { CreateSupportRequestComponent } from './member-trainer/create-support-request/create-support-request.component';
import { SupportRequestDetailsComponent } from './member-trainer/support-request-details/support-request-details.component';
import { SupportRequestsManagementComponent } from './admin/support-requests-management/support-requests-management.component';
import { SupportRequestManagementDetailsComponent } from './admin/support-request-management-details/support-request-management-details.component';

@NgModule({
  declarations: [
    SupportRequestsComponent,
    CreateSupportRequestComponent,
    SupportRequestDetailsComponent,
    SupportRequestsManagementComponent,
    SupportRequestManagementDetailsComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    SharedModule,
    SupportRoutingModule
  ]
})
export class SupportModule {}