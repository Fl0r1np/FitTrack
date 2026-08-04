import { ChatMessage } from './chat-message.model';

export interface ChatRequest {
  prompt: string;
  history: ChatMessage[];
}
