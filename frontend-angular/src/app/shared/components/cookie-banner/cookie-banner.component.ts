import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConsentService } from '../../../core/services/consent.service';
import { AuthService } from '../../../core/services/auth.service';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { lucideShieldCheck, lucideInfo } from '@ng-icons/lucide';
import { PolicyModalComponent } from '../policy-modal/policy-modal.component';

@Component({
  selector: 'app-cookie-banner',
  standalone: true,
  imports: [CommonModule, NgIconComponent, PolicyModalComponent],
  templateUrl: './cookie-banner.component.html',
  styleUrl: './cookie-banner.component.css',
  viewProviders: [provideIcons({ lucideShieldCheck, lucideInfo })]
})
export class CookieBannerComponent implements OnInit {
  isVisible = false;
  showPolicyModal = false;
  isAccepting = false;

  constructor(
    private consentService: ConsentService,
    private authService: AuthService
  ) { }

  ngOnInit() {
    // Subscribe to consent state.
    // We show the banner if hasConsented is FALSE.
    this.consentService.hasConsented$.subscribe(hasConsented => {
      this.isVisible = !hasConsented;
    });

    // Listen to login state dynamically
    this.authService.user$.subscribe(user => {
      if (user) {
        this.consentService.checkServerConsentStatus().subscribe();
      }
    });
  }

  acceptAll() {
    this.isAccepting = true;
    const isLoggedIn = this.authService.isAuthenticated;

    this.consentService.acceptConsent(isLoggedIn).subscribe({
      next: () => {
        this.isAccepting = false;
        this.isVisible = false;
      },
      error: () => {
        this.isAccepting = false;
      }
    });
  }

  openPolicy() {
    this.showPolicyModal = true;
  }

  closePolicy() {
    this.showPolicyModal = false;
  }
}
