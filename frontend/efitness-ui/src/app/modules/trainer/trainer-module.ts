import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { TrainerRoutingModule } from './trainer-routing-module';
import { LayoutModule } from '../layout/layout-module';
import { SharedModule } from '../shared/shared-module';

import { LucideAngularModule } from 'lucide-angular';

import { TrainerDashboardComponent } from './trainer-dashboard/trainer-dashboard.component';
import { TrainingPlansComponent } from './training-plans/training-plans.component';
import { TrainingPlanCreateComponent } from './training-plans/training-plan-create/training-plan-create.component';
import { TrainingPlanEditComponent } from './training-plans/training-plan-edit/training-plan-edit.component';
import { TrainerMembersComponent } from './trainer-members/trainer-members.component';
import { TrainerMemberDetailsComponent } from './trainer-members/trainer-member-details/trainer-member-details.component';

import { TrainingPlansApiService } from '../../api-services/training-plans/training-plans-api.service';
import { TrainerMealPlanAssignmentsComponent } from './meal-plan-assignments/meal-plan-assignments.component';

@NgModule({
  declarations: [
    TrainerDashboardComponent,
    TrainingPlansComponent,
    TrainingPlanCreateComponent,
    TrainingPlanEditComponent,
    TrainerMembersComponent,
    TrainerMemberDetailsComponent,
    TrainerMealPlanAssignmentsComponent,
  ],
  imports: [
    CommonModule,
    FormsModule,
    LayoutModule,
    SharedModule,
    LucideAngularModule,
    TrainerRoutingModule,
  ],
  providers: [
    TrainingPlansApiService,
  ],
})
export class TrainerModule {}