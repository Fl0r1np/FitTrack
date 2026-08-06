import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewChecked, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { marked } from 'marked';
import { ChatService } from '../../services/chat.service';
import { ConfirmService } from '../../services/confirm.service';
import { AuthService } from '../../services/auth.service';
import { ChatMessage, ParsedChatResponse } from './models';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat.component.html',
  styleUrls: ['./chat.component.css']
})
export class ChatComponent implements OnInit, OnDestroy, AfterViewChecked {
  messages: ChatMessage[] = [];
  userInput: string = '';
  isLoading: boolean = false;
  isEmailConfirmed: boolean = false;

  @ViewChild('chatScrollContainer') private chatScrollContainer!: ElementRef;

  private destroy$ = new Subject<void>();
  private cancelRequest$ = new Subject<void>();

  constructor(
    private chatService: ChatService,
    private confirmService: ConfirmService,
    private authService: AuthService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.messages = this.chatService.getHistory();
    this.authService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(user => {
      this.isEmailConfirmed = user?.emailConfirmed ?? false;
    });
  }

  ngAfterViewChecked(): void {
    this.scrollToBottom();
  }

  scrollToBottom(): void {
    try {
      this.chatScrollContainer.nativeElement.scrollTop = this.chatScrollContainer.nativeElement.scrollHeight;
    } catch(err) { }
  }

  sendMessage(): void {
    if (!this.userInput.trim() || this.isLoading) {
      return;
    }

    const prompt = this.userInput;
    this.userInput = ''; // clear input

    // Add user message to UI
    this.messages.push({ role: 'User', content: prompt });
    this.saveState();

    this.isLoading = true;
    this.cdr.detectChanges();

    const historyToSend = this.messages.slice(0, -1);

    this.chatService.sendMessage(prompt, historyToSend)
      .pipe(
        takeUntil(this.destroy$),
        takeUntil(this.cancelRequest$)
      )
      .subscribe({
        next: (response) => {
          this.isLoading = false;
          let parsedResponse: ParsedChatResponse;
          try {
            parsedResponse = JSON.parse(response.rawJson);
          } catch (e) {
            // fallback if json parse fails
            parsedResponse = { message: response.message || 'Error parsing response.' };
          }

          this.messages.push({ role: 'Assistant', content: JSON.stringify(parsedResponse) });
          this.saveState();
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.isLoading = false;
          console.error(err);

          let errorMessage = 'Sorry, I encountered an error connecting to the server.';
          if (err?.error?.message) {
            errorMessage = err.error.message;
          }

          this.messages.push({ role: 'Assistant', content: JSON.stringify({ message: errorMessage }) });
          this.saveState();
          this.cdr.detectChanges();
        }
      });
  }

  cancelProcessing(): void {
    if (this.isLoading) {
      this.cancelRequest$.next();
      this.isLoading = false;
      this.messages.push({ role: 'Assistant', content: JSON.stringify({ message: 'Request cancelled.' }) });
      this.saveState();
      this.cdr.detectChanges();
    }
  }

  async clearChat(): Promise<void> {
    const isConfirmed = await this.confirmService.confirm(
      'Are you sure you want to clear the chat history?',
      'Clear Chat'
    );

    if (isConfirmed) {
      this.messages = [];
      this.chatService.clearHistory();
      this.cdr.detectChanges();
    }
  }

  private saveState(): void {
    this.chatService.saveHistory(this.messages);
  }

  // Helper to safely parse assistant message content for the template
  parseAssistantMessage(content: string): ParsedChatResponse {
    try {
      let cleanContent = content.trim();
      if (cleanContent.startsWith('```json')) {
        cleanContent = cleanContent.replace(/^```json\s*/, '').replace(/\s*```$/, '');
      } else if (cleanContent.startsWith('```')) {
        cleanContent = cleanContent.replace(/^```\s*/, '').replace(/\s*```$/, '');
      }

      const parsed = JSON.parse(cleanContent) as ParsedChatResponse;
      if (parsed.message) {
        parsed.message = marked.parse(parsed.message, { async: false }) as string;
      }
      return parsed;
    } catch (e) {
      return { message: marked.parse(content, { async: false }) as string };
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.cancelRequest$.complete();
  }
}
