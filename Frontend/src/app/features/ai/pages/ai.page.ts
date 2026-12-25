import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';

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
  proposalType: string;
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
  private readonly refreshBus = inject(RefreshBusService);

  readonly conversations = signal<AiConversation[]>([]);
  readonly activeConversation = signal<AiConversation | null>(null);
  readonly messages = signal<AiMessage[]>([]);
  readonly proposals = signal<AiProposal[]>([]);
  input = '';

  ngOnInit(): void {
    this.loadConversations();
    this.loadProposals();
  }

  loadConversations(): void {
    this.http.get<AiConversation[]>(`${API_BASE_URL}/ai/conversations`).subscribe((list) => {
      this.conversations.set(list);
      if (list.length > 0 && !this.activeConversation()) {
        this.selectConversation(list[0]);
      } else if (list.length === 0) {
        this.newConversation();
      }
    });
  }

  loadProposals(): void {
    this.http.get<AiProposal[]>(`${API_BASE_URL}/ai/actions`).subscribe((p) => this.proposals.set(p));
  }

  newConversation(): void {
    this.http.post<AiConversation>(`${API_BASE_URL}/ai/conversations`, {}).subscribe((c) => {
      this.conversations.update((list) => [c, ...list]);
      this.activeConversation.set(c);
      this.messages.set([]);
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
        if (res.proposal) this.loadProposals();
      });
  }

  approve(p: AiProposal): void {
    this.http.post<{ proposal: AiProposal }>(`${API_BASE_URL}/ai/actions/${p.id}/approve`, {}).subscribe(() => {
      this.loadProposals();
      this.refreshBus.notifyActivityChanged();
    });
  }

  reject(p: AiProposal): void {
    this.http.post<AiProposal>(`${API_BASE_URL}/ai/actions/${p.id}/reject`, {}).subscribe(() => {
      this.loadProposals();
    });
  }
}
