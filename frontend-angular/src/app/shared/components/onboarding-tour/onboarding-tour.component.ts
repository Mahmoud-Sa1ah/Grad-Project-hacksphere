import {
    Component, Input, Output, EventEmitter,
    OnInit, OnDestroy, OnChanges,
    HostListener, NgZone
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { OnboardingStep } from '../../../core/services/onboarding.service';

@Component({
    selector: 'app-onboarding-tour',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './onboarding-tour.component.html',
    styleUrl: './onboarding-tour.component.css'
})
export class OnboardingTourComponent implements OnInit, OnDestroy, OnChanges {
    @Input() steps: OnboardingStep[] = [];
    @Input() welcomeText = '';
    @Input() toolName = '';
    @Output() tourComplete = new EventEmitter<void>();

    currentStepIndex = 0;
    displayedText = '';
    isTyping = false;
    showBubble = false;

    // Spotlight positioning (all viewport-relative, works with position:fixed)
    spotlightRect = { top: 0, left: 0, width: 0, height: 0 };
    bubblePosition = { top: 0, left: 0 };
    bubbleArrow: 'top' | 'bottom' | 'left' | 'right' = 'top';

    private typingInterval: any = null;
    private rafId: number | null = null;
    private active = true;
    private currentSelector = '';

    get currentStep(): OnboardingStep | null {
        return this.steps[this.currentStepIndex] ?? null;
    }

    get totalSteps(): number {
        return this.steps.length;
    }

    get progress(): number {
        return this.totalSteps > 0 ? ((this.currentStepIndex + 1) / this.totalSteps) * 100 : 0;
    }

    constructor(private ngZone: NgZone) { }

    ngOnInit(): void {
        if (this.steps.length > 0) {
            this.startTour();
        } else {
            this.dismiss();
        }
    }

    ngOnChanges(): void {
        // Handled by *ngIf in parent
    }

    ngOnDestroy(): void {
        this.active = false;
        this.stopScrollTracking();
        this.cleanup();
    }

    @HostListener('window:resize')
    onWindowResize(): void {
        if (this.showBubble && this.currentSelector) {
            this.positionBubble(this.currentSelector);
        }
    }

    startTour(): void {
        this.currentStepIndex = 0;
        this.showBubble = true;
        this.showStep(0);
    }

    showStep(index: number): void {
        if (index >= this.steps.length) {
            this.dismiss();
            return;
        }

        this.currentStepIndex = index;
        const step = this.steps[index];
        this.currentSelector = step.targetSelector;

        // Stop previous tracking
        this.stopScrollTracking();

        // Scroll target into view, then position and start live tracking
        this.scrollAndTrack(step.targetSelector);

        // Typing effect
        this.displayedText = '';
        this.isTyping = true;
        let charIndex = 0;
        const fullText = step.message;

        if (this.typingInterval) clearInterval(this.typingInterval);
        this.typingInterval = setInterval(() => {
            if (charIndex < fullText.length) {
                this.displayedText += fullText[charIndex];
                charIndex++;
            } else {
                this.isTyping = false;
                clearInterval(this.typingInterval);
                this.typingInterval = null;
            }
        }, 30);
    }

    private scrollAndTrack(selector: string, retryCount = 0): void {
        if (!this.active) return;

        const el = document.querySelector(selector) as HTMLElement;
        if (!el && retryCount < 15) {
            setTimeout(() => this.scrollAndTrack(selector, retryCount + 1), 150);
            return;
        }

        if (!el) {
            // Fallback
            this.positionBubble(selector);
            return;
        }

        const rect = el.getBoundingClientRect();
        const viewportH = window.innerHeight;
        const headerH = 64;

        const isVisible = rect.top >= headerH + 40 && rect.bottom <= viewportH - 40;

        if (!isVisible) {
            // Scroll it into comfortable view
            el.scrollIntoView({ behavior: 'smooth', block: 'center' });
            // Wait for scroll animation, then position and start tracking
            setTimeout(() => {
                if (this.active && this.currentSelector === selector) {
                    this.positionBubble(selector);
                    this.startScrollTracking(selector);
                }
            }, 650);
        } else {
            this.positionBubble(selector);
            this.startScrollTracking(selector);
        }
    }

    /**
     * Use requestAnimationFrame loop to continuously update spotlight
     * whenever the scroll position changes. This makes the highlight
     * follow the element perfectly as the user scrolls.
     */
    private startScrollTracking(selector: string): void {
        const update = () => {
            if (!this.active || !this.showBubble || this.currentSelector !== selector) return;
            this.ngZone.run(() => this.positionBubble(selector));
            this.rafId = requestAnimationFrame(update);
        };
        this.rafId = requestAnimationFrame(update);
    }

    private stopScrollTracking(): void {
        if (this.rafId !== null) {
            cancelAnimationFrame(this.rafId);
            this.rafId = null;
        }
    }

    prevStep(): void {
        if (this.currentStepIndex > 0) {
            this.showStep(this.currentStepIndex - 1);
        }
    }

    nextStep(): void {
        if (this.typingInterval) {
            clearInterval(this.typingInterval);
            this.typingInterval = null;
            this.isTyping = false;
            if (this.currentStep) {
                this.displayedText = this.currentStep.message;
            }
            return;
        }
        this.showStep(this.currentStepIndex + 1);
    }

    dismiss(): void {
        this.showBubble = false;
        this.stopScrollTracking();
        this.cleanup();
        this.tourComplete.emit();
    }

    private positionBubble(selector: string): void {
        if (!this.active) return;

        const el = document.querySelector(selector) as HTMLElement;
        if (!el) return;

        // getBoundingClientRect returns viewport-relative coords — perfect for position:fixed
        const rect = el.getBoundingClientRect();
        const padding = 10;

        this.spotlightRect = {
            top: Math.round(rect.top - padding),
            left: Math.round(rect.left - padding),
            width: Math.round(rect.width + padding * 2),
            height: Math.round(rect.height + padding * 2)
        };

        const bubbleWidth = 360;
        const bubbleHeight = 220;
        const gap = 18;
        const headerH = 64;

        // Prefer top-right of the spotlight
        let bubbleTop = this.spotlightRect.top - bubbleHeight - gap;
        let bubbleLeft = this.spotlightRect.left + this.spotlightRect.width - bubbleWidth;

        // Not enough space above? Place below
        if (bubbleTop < headerH + 10) {
            bubbleTop = this.spotlightRect.top + this.spotlightRect.height + gap;
            this.bubbleArrow = 'top';
        } else {
            this.bubbleArrow = 'bottom';
        }

        // Horizontal: keep in bounds
        bubbleLeft = Math.max(16, Math.min(bubbleLeft, window.innerWidth - bubbleWidth - 16));

        // Vertical: keep in bounds
        const maxTop = window.innerHeight - bubbleHeight - 16;
        bubbleTop = Math.max(headerH + 10, Math.min(bubbleTop, maxTop));

        this.bubblePosition = {
            top: Math.round(bubbleTop),
            left: Math.round(bubbleLeft)
        };
    }

    private cleanup(): void {
        if (this.typingInterval) {
            clearInterval(this.typingInterval);
            this.typingInterval = null;
        }
    }
}
