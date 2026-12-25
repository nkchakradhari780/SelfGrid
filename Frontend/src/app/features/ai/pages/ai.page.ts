import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface AiConversation {
  id: string;
  title: string;
  modelId: string;
}

interface AiMessage {
  id: string;
  role: string;
  content: string;
}

interface AiProposal {
  id: string;
  summary: string;
  diffJson: string;
  status: string;
}

@Component({
  selector: 'app-ai-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './ai.page.html',
  styleUrl: './ai.page.scss',
})
export class AiPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly activeConversation = signal<AiConversation | null>(null);
  readonly messages = signal<AiMessage[]>([]);
  readonly pendingProposal = signal<AiProposal | null>(null);
  input = '';

  ngOnInit(): void {
    this.http.get<AiConversation[]>(`${API_BASE_URL}/ai/conversations`).subscribe((list) => {
      if (list.length > 0) {
        this.selectConversation(list[0]);
      } else {
        this.newConversation();
      }
    });
  }

  newConversation(): void {
    this.http.post<AiConversation>(`${API_BASE_URL}/ai/conversations`, {}).subscribe((c) => {
      this.activeConversation.set(c);
      this.messages.set([]);
      this.pendingProposal.set(null);
    });
  }

  selectConversation(c: AiConversation): void {
    this.activeConversation.set(c);
    this.http.get<AiMessage[]>(`${API_BASE_URL}/ai/conversations/${c.id}/messages`).subscribe((m) => this.messages.set(m));
  }

  send(): void {
    const conv = this.activeConversation();
    if (!conv || !this.input.trim()) return;
    const content = this.input.trim();
    this.input = '';
    this.http
      .post<{ userMessage: AiMessage; assistantMessage: AiMessage; proposal?: AiProposal }>(
        `${API_BASE_URL}/ai/conversations/${conv.id}/messages`,
        { content }
      )
      .subscribe((res) => {
        this.messages.update((list) => [...list, res.userMessage, res.assistantMessage]);
        if (res.proposal) this.pendingProposal.set(res.proposal);
      });
  }

  approve(p: AiProposal): void {
    this.http.post<{ proposal: AiProposal }>(`${API_BASE_URL}/ai/actions/${p.id}/approve`, {}).subscribe((res) => {
      this.pendingProposal.set(res.proposal);
    });
  }

  reject(p: AiProposal): void {
    this.http.post<AiProposal>(`${API_BASE_URL}/ai/actions/${p.id}/reject`, {}).subscribe((res) => {
      this.pendingProposal.set(res);
    });
  }
}
