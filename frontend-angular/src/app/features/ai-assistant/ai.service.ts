import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ChatMessage {
    role: 'user' | 'assistant';
    content: string;
    timestamp: Date;
}

export interface UsageStatsDto {
    // Identifiers
    userId: number;
    planName: string;
    priceMonthly: number;

    // Daily counts
    dailyRequests: number;
    dailyLimit: number;           // -1 = unlimited
    dailyUsagePercent: number;

    // Monthly counts
    monthlyRequests: number;
    monthlyLimit: number;         // -1 = unlimited
    monthlyUsagePercent: number;

    // Tokens
    tokensToday: number;
    tokensThisMonth: number;
    monthlyTokenBudget: number;   // -1 = unlimited

    // Cost
    costToday: number;
    costThisMonth: number;

    // Limit flags
    isDailyLimitExceeded: boolean;
    isMonthlyLimitExceeded: boolean;
    isTokenBudgetExceeded: boolean;
    isRateLimited: boolean;

    // Dates
    billingCycleStart: string;
    nextResetDate: string;
}

export interface SubscriptionPlanDto {
    planId: number;
    name: string;
    dailyLimit: number;
    monthlyLimit: number;
    requestsPerMinute: number;
    requestsPerHour: number;
    monthlyTokenBudget: number;
    priceMonthly: number;
    description: string;
    features: string[];
    isCurrentPlan: boolean;
}

export interface UpgradeResponse {
    success: boolean;
    message: string;
    newPlanName?: string;
}

@Injectable({
    providedIn: 'root'
})
export class AIService {
    private apiUrl = '/api/ai';

    constructor(private http: HttpClient) { }

    chat(dto: { message: string, fileData?: string, fileName?: string, fileType?: string }): Observable<{ response: string }> {
        return this.http.post<{ response: string }>(`${this.apiUrl}/chat`, dto);
    }

    analyzeScan(dto: any): Observable<any> {
        return this.http.post<any>(`${this.apiUrl}/analyze`, dto);
    }

    getUsageStats(): Observable<UsageStatsDto> {
        return this.http.get<UsageStatsDto>(`${this.apiUrl}/usage`);
    }

    getPlans(): Observable<SubscriptionPlanDto[]> {
        return this.http.get<SubscriptionPlanDto[]>(`${this.apiUrl}/plans`);
    }

    upgradePlan(planId: number): Observable<UpgradeResponse> {
        return this.http.post<UpgradeResponse>(`${this.apiUrl}/upgrade`, { planId });
    }

    /**
     * Streams an AI chat response using fetch + SSE.
     * Yields string chunks as they arrive; completes when the server sends [DONE].
     * Uses fetch() because Angular HttpClient doesn't support SSE streaming natively.
     */
    async *chatStream(dto: { message: string; fileData?: string; fileName?: string; fileType?: string }): AsyncGenerator<string> {
        // Get JWT token from localStorage (same key the Angular JWT interceptor uses)
        const token = localStorage.getItem('token') || localStorage.getItem('access_token') || '';

        const response = await fetch(`${this.apiUrl}/chat/stream`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                ...(token ? { 'Authorization': `Bearer ${token}` } : {})
            },
            body: JSON.stringify(dto)
        });

        if (!response.ok || !response.body) {
            throw new Error(`Stream request failed: ${response.status}`);
        }

        const reader = response.body.getReader();
        const decoder = new TextDecoder();
        let buffer = '';

        try {
            while (true) {
                const { done, value } = await reader.read();
                if (done) break;

                buffer += decoder.decode(value, { stream: true });

                // SSE messages are separated by double newline
                const parts = buffer.split('\n\n');
                buffer = parts.pop() ?? '';   // keep incomplete last part

                for (const part of parts) {
                    for (const line of part.split('\n')) {
                        if (!line.startsWith('data:')) continue;
                        const data = line.slice('data:'.length).trim();
                        if (data === '[DONE]') return;
                        try {
                            const parsed = JSON.parse(data) as { chunk: string };
                            if (parsed.chunk) yield parsed.chunk;
                        } catch { /* skip malformed line */ }
                    }
                }
            }
        } finally {
            reader.releaseLock();
        }
    }
}

