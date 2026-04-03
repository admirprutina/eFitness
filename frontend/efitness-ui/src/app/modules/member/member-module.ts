import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MemberRoutingModule } from './member-routing-module';
import { LayoutModule } from '../layout/layout-module';
import { SharedModule } from '../shared/shared-module';

import { LucideAngularModule } from 'lucide-angular';

import { DashboardComponent } from './member-dashboard/member-dashboard.component';
import { UserMembershipComponent } from './membership/membership.component';

import { ShopProductsComponent } from './shop/products/products.component';
import { ShopProductDetailsComponent } from './shop/product-details/product-details.component';
import { ProductReviewsComponent } from './shop/product-details/product-reviews/product-reviews.component';
import { CartComponent } from './shop/cart/cart.component';
import { CheckoutComponent } from './shop/checkout/checkout.component';
import { MemberOrdersComponent } from './shop/orders/orders.component';
import { TrainingPlansComponent } from './training-plans/training-plans.component';
import { TrainingPlansDetailsComponent } from './training-plans/training-plans-details/training-plans-details.component';
import { MemberMealPlansComponent } from './meal-plans/meal-plans.component';
import { MealPlansDetailsComponent } from './meal-plans/meal-plans-details/meal-plans-details.component';

import { TrainingPlansApiService } from '../../api-services/training-plans/training-plans-api.service';

@NgModule({
  declarations: [
    DashboardComponent,
    UserMembershipComponent,
    ShopProductsComponent,
    ShopProductDetailsComponent,
    ProductReviewsComponent,
    CartComponent,
    CheckoutComponent,
    MemberOrdersComponent,
    TrainingPlansComponent,
    TrainingPlansDetailsComponent,
    MemberMealPlansComponent,
    MealPlansDetailsComponent,
  ],
  imports: [
    CommonModule,
    LayoutModule,
    LucideAngularModule,
    MemberRoutingModule,
    FormsModule,
    SharedModule
  ],
  providers: [
    TrainingPlansApiService
  ]
})
export class MemberModule {}