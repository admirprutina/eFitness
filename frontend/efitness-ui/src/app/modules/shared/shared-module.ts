import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RecaptchaModule } from 'ng-recaptcha-angular19';
import { CustomSelectComponent } from './components/custom-select/custom-select.component';
import { ImageZoomModalComponent } from './components/image-zoom-modal/image-zoom-modal.component';
import { RecaptchaComponent } from './components/recaptcha/recaptcha.component';
import { ToastComponent } from './components/toast/toast.component';
import { ConfirmationDialogComponent } from './components/confirmation-dialog/confirmation-dialog.component';

@NgModule({
  declarations: [
    RecaptchaComponent,
    ImageZoomModalComponent,
    ToastComponent,
    CustomSelectComponent,
    ConfirmationDialogComponent
  ],
  imports: [
    CommonModule,
    RecaptchaModule
  ],
  exports: [
    RecaptchaComponent,
    ImageZoomModalComponent,
    ToastComponent,
    CustomSelectComponent,
    ConfirmationDialogComponent
  ]
})
export class SharedModule {}