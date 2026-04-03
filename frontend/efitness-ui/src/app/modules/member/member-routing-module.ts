import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainLayoutComponent } from '../layout/main-layout/main-layout.component';
import { DashboardComponent } from './member-dashboard/member-dashboard.component';
import { UserMembershipComponent } from './membership/membership.component';
import { ShopProductsComponent } from './shop/products/products.component';
import { ShopProductDetailsComponent } from './shop/product-details/product-details.component';
import { CartComponent } from './shop/cart/cart.component';
import { CheckoutComponent } from './shop/checkout/checkout.component';
import { MemberOrdersComponent } from './shop/orders/orders.component';
import { TrainingPlansComponent } from './training-plans/training-plans.component';
import { TrainingPlansDetailsComponent } from './training-plans/training-plans-details/training-plans-details.component';
import { MemberMealPlansComponent } from './meal-plans/meal-plans.component';
import { MealPlansDetailsComponent } from './meal-plans/meal-plans-details/meal-plans-details.component';
import { AuthGuard } from '../../core/guards/auth.guard';

const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },

      {
        path: 'dashboard',
        canActivate: [AuthGuard],
        component: DashboardComponent,
      },

      {
        path: 'membership',
        canActivate: [AuthGuard],
        component: UserMembershipComponent,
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
          import('../notifications/notifications-module').then((m) => m.NotificationsModule
          ),
      },

      {
        path: 'profile',
        canActivate: [AuthGuard],
        loadChildren: () =>
          import('../profile/profile.module').then((m) => m.ProfileModule),
      },

      {
        path: 'shop/products',
        canActivate: [AuthGuard],
        component: ShopProductsComponent,
      },

      {
        path: 'shop/products/:id',
        canActivate: [AuthGuard],
        component: ShopProductDetailsComponent,
      },

      {
        path: 'shop/cart',
        canActivate: [AuthGuard],
        component: CartComponent,
      },

      {
        path: 'shop/checkout',
        canActivate: [AuthGuard],
        component: CheckoutComponent,
      },

      {
        path: 'shop/orders',
        canActivate: [AuthGuard],
        component: MemberOrdersComponent,
      },

      {
        path: 'workouts',
        canActivate: [AuthGuard],
        component: TrainingPlansComponent
      },

      {
        path: 'workouts/:id',
        canActivate: [AuthGuard],
        component: TrainingPlansDetailsComponent
      },

      {
        path: 'nutrition',
        canActivate: [AuthGuard],
        component: MemberMealPlansComponent
      },

      {
        path: 'nutrition/:id',
        canActivate: [AuthGuard],
        component: MealPlansDetailsComponent
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class MemberRoutingModule {}