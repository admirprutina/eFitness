import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing-module';
import { AuthInterceptor } from './core/interceptors/auth.interceptor';
import { AuthApiService } from './api-services/auth/auth-api.service';
import { MembershipApiService } from './api-services/membership/membership-api.service';
import { SubscriptionApiService } from './api-services/subscription/subscription-api.service';
import { ProductsApiService } from './api-services/products/products-api.service';
import { ReviewsApiService } from './api-services/reviews/reviews-api.service';
import { ReactionsApiService } from './api-services/reactions/reactions-api.service';
import { provideFirebaseApp, initializeApp } from '@angular/fire/app';
import { provideMessaging, getMessaging } from '@angular/fire/messaging';
import { environment } from '../environments/environment';
import { SharedModule } from './modules/shared/shared-module';

@NgModule({
  declarations: [AppComponent],
  imports: [
    BrowserModule,
    HttpClientModule,
    AppRoutingModule,
    SharedModule
  ],
  providers: [
    AuthApiService,
    MembershipApiService,
    SubscriptionApiService,
    ProductsApiService,
    ReviewsApiService,
    ReactionsApiService,

    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true },

    provideFirebaseApp(() => initializeApp(environment.firebase)),
    provideMessaging(() => getMessaging()),
  ],
  bootstrap: [AppComponent],
})
export class AppModule {}