import { Component, OnInit } from '@angular/core';
import { FirebaseMessagingService } from './core/services/firebase/firebase-messaging.service';

@Component({
  selector: 'app-root',
  standalone: false,
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
})
export class AppComponent implements OnInit {
  title = 'efitness-ui';

  constructor(private firebaseMessaging: FirebaseMessagingService) {}

  ngOnInit(): void {
    this.firebaseMessaging.listen();
  }
}