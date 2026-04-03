import { Component, EventEmitter, Output } from '@angular/core';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-recaptcha',
  standalone: false,
  templateUrl: './recaptcha.component.html',
  styleUrls: ['./recaptcha.component.css'],
})
export class RecaptchaComponent {
  siteKey = environment.recaptcha.siteKey;

  @Output() tokenChange = new EventEmitter<string | null>();

  onResolved(token: string | null) {
    this.tokenChange.emit(token);
  }
}
