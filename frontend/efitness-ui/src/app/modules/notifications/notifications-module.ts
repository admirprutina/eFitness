import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { NotificationsRoutingModule } from './notifications-routing-module';
import { SharedModule } from '../shared/shared-module';

import { NotificationsComponent } from './notifications.component';

@NgModule({
  declarations: [
    NotificationsComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    SharedModule,
    NotificationsRoutingModule
  ]
})
export class NotificationsModule {}