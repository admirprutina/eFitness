import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { LayoutModule } from '../layout/layout-module';
import { AdminRoutingModule } from './admin-routing-module';
import { SharedModule } from '../shared/shared-module'; 
import { AdminTrainerAssignmentsComponent } from './trainer-assignments/trainer-assignments.component';
import { AdminTrainerMembersComponent } from './trainer-assignments/trainer-members/trainer-members.component';
import { AdminDashboardComponent } from './admin-dashboard/admin-dashboard.component';
import { AdminAnalyticsComponent } from './admin-analytics/admin-analytics.component';
import { AdminProductsComponent } from './products/pages/products/products.component';
import { AdminProductCreateComponent } from './products/pages/product-create/product-create.component';
import { AdminProductEditComponent } from './products/pages/product-edit/product-edit.component';
import { AdminProductImagesComponent } from './products/pages/product-images/product-images.component';
import { AdminSubscriptionActivitiesComponent } from './subscription-activities/subscription-activities.component';

@NgModule({
  declarations: [
    AdminDashboardComponent,
    AdminAnalyticsComponent,
    AdminProductsComponent,
    AdminProductCreateComponent,
    AdminProductEditComponent,
    AdminProductImagesComponent,
    AdminSubscriptionActivitiesComponent,
    AdminTrainerAssignmentsComponent,
    AdminTrainerMembersComponent,
  ],
  imports: [
    CommonModule,
    LayoutModule,
    FormsModule,
    AdminRoutingModule,
    SharedModule   
  ],
  
})
export class AdminModule {}