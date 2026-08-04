import { ChatMessageRole } from './chat-message-role.enum';

export interface ChatMessage {
  role: ChatMessageRole;
  content: string;
}
