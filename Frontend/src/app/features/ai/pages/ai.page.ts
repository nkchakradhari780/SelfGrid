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
  template: `
    <div class="max-w-4xl space-y-6">
      <div class="flex items-center justify-between">
        <h1 class="text-2xl font-bold">AI Assistant</h1>
        <button (click)="newConversation()" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-3 py-1.5 text-xs font-medium">
          New Chat
        </button>
      </div>

      @if (activeConversation(); as conv) {
        <div class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4 space-y-4">
          <div class="space-y-2 max-h-80 overflow-y-auto">
            @for (m of messages(); track m.id) {
              <div [class]="m.role === 'user' ? 'text-right' : 'text-left'">
                <span class="inline-block rounded-lg px-3 py-2 text-sm" [class]="m.role === 'user' ? 'bg-slate-900 text-white' : 'bg-slate-100 dark:bg-slate-800'">
                  {{ m.content }}
                </span>
              </div>
            }
          </div>

          @if (pendingProposal(); as prop) {
            <div class="rounded-lg border border-amber-300 bg-amber-50 dark:bg-amber-950/30 p-3 space-y-2 text-sm">
              <p class="font-semibold">Proposed Action: {{ prop.summary }}</p>
              <pre class="text-xs overflow-x-auto bg-white/70 dark:bg-slate-900 p-2 rounded">{{ prop.diffJson }}</pre>
              @if (prop.status === 'pending') {
                <div class="flex gap-2">
                  <button (click)="approve(prop)" class="rounded bg-emerald-600 text-white px-3 py-1 text-xs">Approve</button>
                  <button (click)="reject(prop)" class="rounded bg-rose-600 text-white px-3 py-1 text-xs">Reject</button>
                </div>
              } @else {
                <p class="text-xs font-medium">Status: {{ prop.status }}</p>
              }
            </div>
          }

          <form (ngSubmit)="send()" class="flex gap-2">
            <input [(ngModel)]="input" name="input" placeholder="Ask AI to generate a weekly plan..." required class="flex-1 rounded-lg border px-3 py-2 text-sm bg-transparent" />
            <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">Send</button>
          </form>
        </div>
      }
    </div>
  `,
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
