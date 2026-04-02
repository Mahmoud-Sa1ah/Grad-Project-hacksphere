import { Component, OnInit, ViewChild, ElementRef, AfterViewChecked, NgZone, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AIService, UsageStatsDto } from '../ai.service';
import { AuthService } from '../../../core/services/auth.service';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { lucideSend, lucideBot, lucideUser, lucideLoader, lucidePaperclip, lucideFileText, lucideX, lucideTrash2, lucideSquare } from '@ng-icons/lucide';
import { ToastrService } from 'ngx-toastr';
import { RouterLink } from '@angular/router';

interface ChatMessage {
    role: 'user' | 'assistant';
    content: string;
    timestamp: Date;
}

@Component({
    selector: 'app-ai-chat',
    standalone: true,
    imports: [CommonModule, FormsModule, NgIconComponent, RouterLink],
    templateUrl: './ai-chat.component.html',
    styleUrl: './ai-chat.component.css',
    viewProviders: [provideIcons({ lucideSend, lucideBot, lucideUser, lucideLoader, lucidePaperclip, lucideFileText, lucideX, lucideTrash2, lucideSquare })]
})
export class AIChatComponent implements OnInit, AfterViewChecked {
    @ViewChild('scrollContainer') private scrollContainer!: ElementRef;

    messages: ChatMessage[] = [];
    newMessage = '';
    loading = false;
    isStreaming = false;
    isLimitExceeded = false;
    limitMessage = '';
    selectedFile: File | null = null;
    fileBase64: string | null = null;
    @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
    private isNearBottom = true;
    private abortController: AbortController | null = null;

    recommendations = [
        'Analyze my last scan',
        'How to use Nmap effectively?',
        'Explain SQL Injection vulnerabilities',
        'Recommend next steps for my report',
        'Security best practices for web apps'
    ];

    constructor(
        private aiService: AIService,
        private authService: AuthService,
        private toastr: ToastrService,
        private ngZone: NgZone,
        private cdr: ChangeDetectorRef
    ) { }

    private get historyKey(): string {
        const userId = this.authService.currentUserValue?.userId ?? 'guest';
        return `ai_chat_history_${userId}`;
    }

    ngOnInit() {
        this.loadHistory();
        this.checkUsageLimits();
        if (this.messages.length === 0) {
            this.messages.push({
                role: 'assistant',
                content: 'Hello! I am your AI Security Assistant. How can I help you with your pentesting tasks today?',
                timestamp: new Date()
            });
        }
    }

    /** Fetch usage stats and determine if user has exceeded their plan limits */
    checkUsageLimits() {
        this.aiService.getUsageStats().subscribe({
            next: (stats: UsageStatsDto) => {
                if (stats.isDailyLimitExceeded) {
                    this.isLimitExceeded = true;
                    this.limitMessage = `You've used all ${stats.dailyLimit} daily AI requests. Upgrade your plan to continue chatting.`;
                } else if (stats.isMonthlyLimitExceeded) {
                    this.isLimitExceeded = true;
                    this.limitMessage = `You've used all ${stats.monthlyLimit} monthly AI requests. Upgrade your plan to continue chatting.`;
                } else {
                    this.isLimitExceeded = false;
                    this.limitMessage = '';
                }
            },
            error: () => { /* silently ignore — don't block chat if usage check fails */ }
        });
    }

    ngAfterViewChecked() {
        if (this.isNearBottom) this.scrollToBottom();
    }

    onScroll(event: any): void {
        const el = event.target;
        this.isNearBottom = el.scrollHeight - el.scrollTop - el.clientHeight <= 50;
    }

    scrollToBottom(force = false): void {
        if (!this.isNearBottom && !force) return;
        try { this.scrollContainer.nativeElement.scrollTop = this.scrollContainer.nativeElement.scrollHeight; }
        catch { }
    }

    loadHistory() {
        const history = localStorage.getItem(this.historyKey);
        if (history) {
            try {
                this.messages = JSON.parse(history).map((m: any) => ({ ...m, timestamp: new Date(m.timestamp) }));
            } catch { }
        }
    }

    saveHistory() {
        localStorage.setItem(this.historyKey, JSON.stringify(this.messages));
    }

    clearChat() {
        if (confirm('Are you sure you want to clear the chat history?')) {
            this.messages = [{ role: 'assistant', content: 'Chat history cleared. How can I help you?', timestamp: new Date() }];
            this.saveHistory();
        }
    }

    useRecommendation(text: string) {
        this.newMessage = text;
        this.sendMessage();
    }

    onFileSelected(event: any) {
        const file = event.target.files[0];
        if (file) {
            if (!['application/pdf', 'text/plain'].includes(file.type)) {
                this.toastr.error('Only PDF and Text files are supported');
                return;
            }
            this.selectedFile = file;
            const reader = new FileReader();
            reader.onload = () => {
                const base64 = reader.result as string;
                this.fileBase64 = base64.split(',')[1];
            };
            reader.readAsDataURL(file);
        }
    }

    removeFile() {
        this.selectedFile = null;
        this.fileBase64 = null;
        if (this.fileInput) this.fileInput.nativeElement.value = '';
    }

    async sendMessage() {
        if (!this.newMessage.trim() && !this.selectedFile) return;
        if (this.isStreaming || this.loading) return;

        const chatDto: any = { message: this.newMessage };
        if (this.selectedFile && this.fileBase64) {
            chatDto.fileData = this.fileBase64;
            chatDto.fileName = this.selectedFile.name;
            chatDto.fileType = this.selectedFile.type;
        }

        // Push user message
        this.messages.push({
            role: 'user',
            content: this.newMessage + (this.selectedFile ? `\n[Attached: ${this.selectedFile.name}]` : ''),
            timestamp: new Date()
        });

        this.newMessage = '';
        this.removeFile();
        this.loading = true;
        this.saveHistory();
        setTimeout(() => this.scrollToBottom(true), 0);

        // Add empty placeholder for the assistant's response
        const assistantMsg: ChatMessage = { role: 'assistant', content: '', timestamp: new Date() };
        this.messages.push(assistantMsg);
        const msgIndex = this.messages.length - 1;

        // --- Try streaming first, fallback to regular chat ---
        let streamWorked = false;
        try {
            const stream = this.aiService.chatStream(chatDto);
            let firstChunk = true;

            for await (const chunk of stream) {
                if (firstChunk) {
                    firstChunk = false;
                    this.loading = false;
                    this.isStreaming = true;
                    streamWorked = true;
                }
                this.ngZone.run(() => {
                    this.messages[msgIndex].content += chunk;
                    this.cdr.markForCheck();
                    if (this.isNearBottom) this.scrollToBottom(true);
                });
            }

            if (streamWorked) {
                // Stream completed successfully
                this.isStreaming = false;
                this.saveHistory();
                this.ngZone.run(() => this.cdr.markForCheck());
                return;
            }
        } catch (streamErr: any) {
            // Stream failed (endpoint may not exist yet) — fall through to regular chat
            console.warn('[AI Chat] Streaming failed, falling back to regular chat:', streamErr?.message);
        }

        // --- Fallback: non-streaming regular chat ---
        this.isStreaming = false;
        this.loading = true;
        this.messages[msgIndex].content = ''; // reset any partial content

        this.aiService.chat(chatDto).subscribe({
            next: (res: any) => {
                this.messages[msgIndex].content = res.response;
                this.saveHistory();
                this.loading = false;
                this.ngZone.run(() => this.cdr.markForCheck());
            },
            error: () => {
                this.toastr.error('Failed to get AI response');
                this.messages[msgIndex].content = 'Sorry, I encountered an error. Please try again.';
                this.saveHistory();
                this.loading = false;
                this.ngZone.run(() => this.cdr.markForCheck());
            }
        });
    }

    /** Stop an in-progress stream */
    stopStream() {
        this.abortController?.abort();
        this.isStreaming = false;
        this.loading = false;
    }
}
