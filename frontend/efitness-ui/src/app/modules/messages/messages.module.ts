import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MessagesRoutingModule } from './messages-routing.module';
import { SharedModule } from '../shared/shared-module';

import { MessagesPageComponent } from './pages/messages-page/messages-page.component';

import { ConversationListComponent } from './components/conversation-list/conversation-list.component';
import { ChatWindowComponent } from './components/chat-window/chat-window.component';

import { ChatRealtimeService } from './services/chat-realtime.service';
import { ChatService } from './services/chat.service';

import { ChatApiService } from '../../api-services/messages/chat-api.service';

@NgModule({
  declarations: [
    MessagesPageComponent,
    ConversationListComponent,
    ChatWindowComponent,
  ],
  imports: [
    CommonModule,
    FormsModule,
    MessagesRoutingModule,
    SharedModule,
  ],
  providers: [
    ChatApiService,
    ChatRealtimeService,
    ChatService,
  ],
})
export class MessagesModule {}