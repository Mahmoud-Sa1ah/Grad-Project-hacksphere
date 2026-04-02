import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { LabService } from '../lab.service';
import { Lab, LabResult, SolvedUser } from '../../../core/models/lab.model';
import { ToastrService } from 'ngx-toastr';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { UserMiniProfileCardComponent } from '../../../shared/components/user-mini-profile-card/user-mini-profile-card.component';
import {
  lucideArrowLeft,
  lucideGraduationCap,
  lucideTrophy,
  lucideCircleCheck,
  lucideTarget,
  lucideSend,
  lucideClock,
  lucideCalendar,
  lucideUser,
  lucideDownload,
  lucidePlay,
  lucideSquare,
  lucideGlobe,
  lucideTimer
} from '@ng-icons/lucide';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-lab-details',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, NgIconComponent, UserMiniProfileCardComponent],
  templateUrl: './lab-details.component.html',
  styleUrl: './lab-details.component.css',
  viewProviders: [provideIcons({
    lucideArrowLeft,
    lucideGraduationCap,
    lucideTrophy,
    lucideCircleCheck,
    lucideTarget,
    lucideSend,
    lucideClock,
    lucideCalendar,
    lucideUser,
    lucideDownload,
    lucidePlay,
    lucideSquare,
    lucideGlobe,
    lucideTimer
  })]
})
export class LabDetailsComponent implements OnInit, OnDestroy {
  lab: Lab | null = null;
  solvers: SolvedUser[] = [];
  myResult: LabResult | null = null;
  loading = true;
  submissionDetails = '';
  submitting = false;
  labId: number | null = null;

  // Container challenge state
  machineStarting = false;
  machineRunning = false;
  machineStopping = false;
  machineIp = '';
  machinePort = 0;
  containerId = '';

  // Countdown timer state
  expiresAt: Date | null = null;
  countdownDisplay = '';
  private countdownInterval: any = null;

  selectedUserId: number | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private labService: LabService,
    private toastr: ToastrService
  ) { }
  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const slug = params.get('slug');
      if (slug) {
        this.loadLabDetails(slug);
      }
    });
  }

  openMiniProfile(userId: number) {
    this.selectedUserId = userId;
  }

  closeMiniProfile() {
    this.selectedUserId = null;
  }

  ngOnDestroy() {
    this.stopCountdown();
  }

  loadLabDetails(slug: string) {
    this.loading = true;

    // First fetch the lab by slug to get the labId
    this.labService.getLab(slug).subscribe({
      next: (lab) => {
        this.lab = lab;
        this.labId = lab.labId;

        // Now fetch relative data using labId
        forkJoin({
          solvers: this.labService.getSolvers(this.labId),
          results: this.labService.getLabResults(),
          status: this.labService.getLabStatus(this.labId)
        }).subscribe({
          next: (data: any) => {
            this.solvers = data.solvers;
            this.myResult = data.results.find((r: LabResult) => r.labId === this.labId) || null;

            // Restore machine state
            if (data.status && data.status.isRunning) {
              this.machineRunning = true;
              this.machineIp = data.status.domain || 'localhost';
              this.machinePort = data.status.port || 0;
              this.containerId = data.status.containerId || '';

              // Start countdown from the expiration returned by the API
              if (data.status.expiresAt) {
                this.expiresAt = new Date(data.status.expiresAt);
                this.startCountdown();
              }
            }

            this.loading = false;
          },
          error: (err) => {
            console.error('Failed to load related data', err);
            this.loading = false;
          }
        });
      },
      error: () => {
        console.error('Failed to load lab details');
        this.toastr.error('Lab not found');
        this.router.navigate(['/labs']);
        this.loading = false;
      }
    });
  }

  handleSubmit() {
    if (!this.submissionDetails.trim()) {
      this.toastr.error('Please provide your solution');
      return;
    }

    if (!this.labId || !this.lab?.slug) return;

    this.submitting = true;
    this.labService.submitLab(this.labId, this.submissionDetails).subscribe({
      next: () => {
        this.toastr.success('🎉 Correct flag! Challenge solved!');
        this.submissionDetails = '';
        this.loadLabDetails(this.lab!.slug);
        this.submitting = false;
      },
      error: () => {
        this.toastr.error('Failed to submit solution');
        this.submitting = false;
      }
    });
  }

  handleDownloadChallenge() {
    if (!this.labId) return;
    this.labService.downloadChallenge(this.labId).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = this.lab?.downloadPath?.split('/').pop() || 'challenge.zip';
        link.click();
        window.URL.revokeObjectURL(url);
        this.toastr.success('Challenge downloaded!');
      },
      error: () => {
        this.toastr.error('Failed to download challenge file');
      }
    });
  }

  handleStartMachine() {
    if (!this.labId) return;
    this.machineStarting = true;
    this.labService.startLab(this.labId).subscribe({
      next: (instance: any) => {
        this.machineRunning = true;
        this.machineStarting = false;
        this.machineIp = 'localhost';
        this.machinePort = instance.assignedPort;
        this.containerId = instance.containerId;
        this.toastr.success('Challenge machine started!');

        // Fetch the status to get the exact expiration time
        if (this.labId) {
          this.labService.getLabStatus(this.labId).subscribe({
            next: (status: any) => {
              if (status && status.expiresAt) {
                this.expiresAt = new Date(status.expiresAt);
                this.startCountdown();
              }
            }
          });
        }
      },
      error: () => {
        this.machineStarting = false;
        this.toastr.error('Failed to start machine');
      }
    });
  }

  handleStopMachine() {
    if (!this.labId) return;
    this.machineStopping = true;
    this.labService.stopLab(this.labId).subscribe({
      next: () => {
        this.resetMachineState();
        this.toastr.success('Challenge machine stopped.');
      },
      error: () => {
        this.machineStopping = false;
        this.toastr.error('Failed to stop machine');
      }
    });
  }

  getMachineUrl(): string {
    return `http://${this.machineIp}:${this.machinePort}`;
  }

  // ════════════════════════════════════════════
  // Countdown Timer Logic
  // ════════════════════════════════════════════

  private startCountdown() {
    this.stopCountdown(); // Clear any existing interval
    this.updateCountdown(); // Immediate first update

    this.countdownInterval = setInterval(() => {
      this.updateCountdown();
    }, 1000);
  }

  private stopCountdown() {
    if (this.countdownInterval) {
      clearInterval(this.countdownInterval);
      this.countdownInterval = null;
    }
  }

  private updateCountdown() {
    if (!this.expiresAt) {
      this.countdownDisplay = '';
      return;
    }

    const now = new Date().getTime();
    const expiry = this.expiresAt.getTime();
    const diff = expiry - now;

    if (diff <= 0) {
      // Lab expired — auto-reset to "Start Machine" state
      this.countdownDisplay = 'EXPIRED';
      this.stopCountdown();
      this.resetMachineState();
      this.toastr.warning('Lab session has expired. The machine has been stopped.');
      return;
    }

    const hours = Math.floor(diff / (1000 * 60 * 60));
    const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60));
    const seconds = Math.floor((diff % (1000 * 60)) / 1000);

    if (hours > 0) {
      this.countdownDisplay = `${this.pad(hours)}:${this.pad(minutes)}:${this.pad(seconds)}`;
    } else {
      this.countdownDisplay = `${this.pad(minutes)}:${this.pad(seconds)}`;
    }
  }

  private pad(n: number): string {
    return n < 10 ? '0' + n : '' + n;
  }

  private resetMachineState() {
    this.machineRunning = false;
    this.machineStopping = false;
    this.machineIp = '';
    this.machinePort = 0;
    this.containerId = '';
    this.expiresAt = null;
    this.countdownDisplay = '';
    this.stopCountdown();
  }

  /** Returns the countdown urgency class for styling */
  getCountdownClass(): string {
    if (!this.expiresAt) return '';
    const diff = this.expiresAt.getTime() - new Date().getTime();
    const minutesLeft = diff / (1000 * 60);

    if (minutesLeft <= 5) return 'text-red-500 dark:text-red-400 animate-pulse';
    if (minutesLeft <= 15) return 'text-amber-500 dark:text-amber-400';
    return 'text-emerald-500 dark:text-emerald-400';
  }

  getDifficultyColor(difficulty: string): string {
    switch (difficulty?.toLowerCase()) {
      case 'easy':
      case 'beginner':
        return 'bg-emerald-600/20 text-emerald-400 border border-emerald-500/30';
      case 'medium':
      case 'intermediate':
        return 'bg-amber-600/20 text-amber-400 border border-amber-500/30';
      case 'hard':
      case 'advanced':
        return 'bg-rose-600/20 text-rose-400 border border-rose-500/30';
      default:
        return 'bg-slate-600/20 text-slate-400 border border-slate-500/30';
    }
  }
}
