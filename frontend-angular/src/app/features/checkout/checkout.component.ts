import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AIService, SubscriptionPlanDto } from '../ai-assistant/ai.service';

@Component({
    selector: 'app-checkout',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterModule],
    templateUrl: './checkout.component.html',
    styleUrls: ['./checkout.component.css']
})
export class CheckoutComponent implements OnInit {
    plan: SubscriptionPlanDto | null = null;
    loading = true;
    processing = false;
    error = '';
    success = false;

    // Card form fields
    cardName = '';
    cardNumber = '';
    expiry = '';
    cvv = '';

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private aiService: AIService
    ) { }

    ngOnInit(): void {
        const planId = Number(this.route.snapshot.queryParamMap.get('planId'));
        if (!planId) { this.router.navigate(['/plans']); return; }

        this.aiService.getPlans().subscribe({
            next: (plans) => {
                this.plan = plans.find(p => p.planId === planId) || null;
                if (!this.plan || this.plan.priceMonthly === 0) {
                    // Free plan — no payment needed, just upgrade
                    this.upgradeFree(planId);
                } else {
                    this.loading = false;
                }
            },
            error: () => { this.loading = false; this.error = 'Failed to load plan details.'; }
        });
    }

    private upgradeFree(planId: number): void {
        this.aiService.upgradePlan(planId).subscribe({
            next: () => this.router.navigate(['/plans'], { queryParams: { upgraded: 'true' } }),
            error: () => { this.loading = false; this.error = 'Upgrade failed. Please try again.'; }
        });
    }

    get formattedCard(): string {
        return this.cardNumber.replace(/\D/g, '').replace(/(.{4})/g, '$1 ').trim().slice(0, 19);
    }

    onCardInput(event: any): void {
        const raw = event.target.value.replace(/\D/g, '').slice(0, 16);
        this.cardNumber = raw.replace(/(.{4})/g, '$1 ').trim();
    }

    onExpiryInput(event: any): void {
        let raw = event.target.value.replace(/\D/g, '').slice(0, 4);
        if (raw.length > 2) raw = raw.slice(0, 2) + '/' + raw.slice(2);
        this.expiry = raw;
    }

    onCvvInput(event: any): void {
        this.cvv = event.target.value.replace(/\D/g, '').slice(0, 4);
    }

    get isFormValid(): boolean {
        return (
            this.cardName.trim().length >= 2 &&
            this.cardNumber.replace(/\s/g, '').length === 16 &&
            /^\d{2}\/\d{2}$/.test(this.expiry) &&
            this.cvv.length >= 3
        );
    }

    submit(): void {
        if (!this.isFormValid || !this.plan) return;
        this.processing = true;
        this.error = '';

        // Simulate payment processing (1.5s), then call upgrade API
        setTimeout(() => {
            this.aiService.upgradePlan(this.plan!.planId).subscribe({
                next: (res) => {
                    this.processing = false;
                    if (res.success) {
                        this.success = true;
                        setTimeout(() => this.router.navigate(['/plans'], { queryParams: { upgraded: 'true' } }), 2500);
                    } else {
                        this.error = res.message || 'Payment failed. Please try again.';
                    }
                },
                error: () => {
                    this.processing = false;
                    this.error = 'Payment failed. Please check your details and try again.';
                }
            });
        }, 1500);
    }
}
