import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AIService, UsageStatsDto } from '../ai.service';
import { interval, Subscription } from 'rxjs';
import { switchMap, startWith } from 'rxjs/operators';

@Component({
    selector: 'app-usage-stats',
    standalone: true,
    imports: [CommonModule, RouterModule, DatePipe],
    templateUrl: './usage-stats.component.html',
    styleUrls: ['./usage-stats.component.css']
})
export class UsageStatsComponent implements OnInit, OnDestroy {
    stats: UsageStatsDto | null = null;
    error = false;
    private refreshSub?: Subscription;

    constructor(private aiService: AIService) { }

    get tokenPercent(): number {
        if (!this.stats || this.stats.monthlyTokenBudget <= 0) return 0;
        return Math.min(100, Math.round((this.stats.tokensThisMonth / this.stats.monthlyTokenBudget) * 100));
    }

    ngOnInit(): void {
        this.load();
    }

    load(): void {
        this.refreshSub?.unsubscribe();
        this.refreshSub = interval(60_000).pipe(
            startWith(0),
            switchMap(() => this.aiService.getUsageStats())
        ).subscribe({
            next: (data) => { this.stats = data; this.error = false; },
            error: () => { this.error = true; }
        });
    }

    retry(): void {
        this.error = false;
        this.stats = null;
        this.load();
    }

    ngOnDestroy(): void {
        this.refreshSub?.unsubscribe();
    }

    formatTokens(tokens: number): string {
        if (tokens >= 1_000_000) return (tokens / 1_000_000).toFixed(1) + 'M';
        if (tokens >= 1_000) return (tokens / 1_000).toFixed(1) + 'K';
        return tokens.toString();
    }
}
