import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, Subject, tap } from 'rxjs';
import { ConfigService } from './ConfigService';
import { ChatMessage, ChatRequest, ChatResponse } from '../domain/chat/models';

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private apiUrl: string;
  private readonly LOCAL_STORAGE_KEY = 'joey_chat_history';
  private abortController: AbortController | null = null;

  constructor(private http: HttpClient, private configService: ConfigService) {
    this.apiUrl = `${this.configService.apiUrl}/Chat`;
  }

  getHistory(): ChatMessage[] {
    const historyJson = localStorage.getItem(this.LOCAL_STORAGE_KEY);
    if (historyJson) {
      try {
        return JSON.parse(historyJson);
      } catch (e) {
        console.error('Failed to parse chat history from localStorage', e);
        return [];
      }
    }
    return [];
  }

  saveHistory(history: ChatMessage[]): void {
    localStorage.setItem(this.LOCAL_STORAGE_KEY, JSON.stringify(history));
  }

  clearHistory(): void {
    localStorage.removeItem(this.LOCAL_STORAGE_KEY);
  }

  sendMessage(prompt: string, history: ChatMessage[]): Observable<ChatResponse> {
    const request: ChatRequest = { prompt, history };
    
    if (this.abortController) {
      this.abortController.abort();
    }
    
    // We create a new AbortController for each request to allow cancellation
    // However, since Angular's HttpClient doesn't natively take an AbortSignal in older versions,
    // we use standard RxJS takeUntil pattern in the component, or we can just rely on component unsubscription.
    // For simplicity, we just return the observable and handle cancellation via RxJS in the component.

    return this.http.post<ChatResponse>(`${this.apiUrl}/message`, request);
  }
}
