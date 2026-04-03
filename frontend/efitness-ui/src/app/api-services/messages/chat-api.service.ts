import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

import {
  ConversationDto,
  HistoryMessageDto,
  ContactDto,
  ClearConversationRequest,
} from './chat-api.models';

@Injectable({ providedIn: 'root' })
export class ChatApiService {
  private readonly baseUrl = `${environment.apiUrl.replace(/\/+$/, '')}/ChatMessages`;

  constructor(private http: HttpClient) {}

  getConversations(): Observable<ConversationDto[]> {
    return this.http.get<ConversationDto[]>(`${this.baseUrl}/conversations`);
  }

  getHistory(memberId: number, trainerId: number): Observable<HistoryMessageDto[]> {
    return this.http.get<HistoryMessageDto[]>(
      `${this.baseUrl}/history`,
      { params: { memberId, trainerId } }
    );
  }

  getContacts(): Observable<ContactDto[]> {
    return this.http.get<ContactDto[]>(`${this.baseUrl}/contacts`);
  }

  clearConversation(payload: ClearConversationRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/clear`, payload);
  }

  markAsRead(payload: ClearConversationRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/mark-as-read`, payload);
  }
}
