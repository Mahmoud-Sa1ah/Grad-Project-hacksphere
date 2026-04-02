import { Component, OnInit, ViewEncapsulation } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AIService, SubscriptionPlanDto, UsageStatsDto } from '../ai-assistant/ai.service';

@Component({
    selector: 'app-plans',
    standalone: true,
    imports: [CommonModule, RouterModule],
    templateUrl: './plans.component.html',
    styleUrls: ['./plans.component.css'],
    encapsulation: ViewEncapsulation.None
})
export class PlansComponent implements OnInit {
    plans: SubscriptionPlanDto[] = [];
    usage: UsageStatsDto | null = null;
    loading = true;
    upgrading = false;
    selectedPlanId?: number;
    successMsg = '';
    errorMsg = '';

    constructor(private aiService: AIService, private router: Router, private route: ActivatedRoute) { }

    ngOnInit(): void {
        // Show success banner if redirected back from checkout
        if (this.route.snapshot.queryParamMap.get('upgraded') === 'true') {
            this.successMsg = '✓ Plan upgraded successfully!';
            setTimeout(() => this.successMsg = '', 6000);
        }

        this.aiService.getPlans().subscribe({
            next: (plans) => { this.plans = plans; this.loading = false; },
            error: () => { this.loading = false; }
        });

        this.aiService.getUsageStats().subscribe({
            next: (u) => this.usage = u,
            error: () => { }
        });
    }

    selectPlan(plan: SubscriptionPlanDto): void {
        if (plan.isCurrentPlan || this.upgrading) return;
        this.successMsg = '';
        this.errorMsg = '';

        if (plan.priceMonthly > 0) {
            // Paid plan → go to checkout
            this.router.navigate(['/checkout'], { queryParams: { planId: plan.planId } });
            return;
        }

        // Free / downgrade — apply immediately without payment
        this.upgrading = true;
        this.selectedPlanId = plan.planId;
        this.aiService.upgradePlan(plan.planId).subscribe({
            next: (res) => {
                this.upgrading = false;
                if (res.success) {
                    this.successMsg = `✓ Successfully switched to ${plan.name} plan!`;
                    this.plans.forEach(p => p.isCurrentPlan = p.planId === plan.planId);
                    if (this.usage) this.usage.planName = plan.name;
                    setTimeout(() => this.successMsg = '', 5000);
                } else {
                    this.errorMsg = res.message || 'Unable to change plan.';
                    setTimeout(() => this.errorMsg = '', 5000);
                }
            },
            error: () => {
                this.upgrading = false;
                this.errorMsg = 'Network error. Please try again.';
                setTimeout(() => this.errorMsg = '', 5000);
            }
        });
    }
}
