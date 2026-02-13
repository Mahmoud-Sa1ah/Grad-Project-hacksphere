import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { LabService } from '../lab.service';
import { Lab, LabResult, SolvedUser } from '../../../core/models/lab.model';
import { ToastrService } from 'ngx-toastr';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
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
  lucideGlobe
} from '@ng-icons/lucide';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-lab-details',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, NgIconComponent],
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
    lucideGlobe
  })]
})
export class LabDetailsComponent implements OnInit {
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

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private labService: LabService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.labId = +id;
        this.loadLabDetails();
      }
    });
  }

  loadLabDetails() {
    if (!this.labId) return;
    this.loading = true;

    forkJoin({
      lab: this.labService.getLab(this.labId),
      solvers: this.labService.getSolvers(this.labId),
      results: this.labService.getLabResults()
    }).subscribe({
      next: (data: any) => {
        this.lab = data.lab;
        this.solvers = data.solvers;
        this.myResult = data.results.find((r: LabResult) => r.labId === this.labId) || null;
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load lab details', err);
        this.toastr.error('Failed to load lab details');
        this.router.navigate(['/labs']);
      }
    });
  }

  handleSubmit() {
    if (!this.submissionDetails.trim()) {
      this.toastr.error('Please provide your solution');
      return;
    }

    if (!this.labId) return;

    this.submitting = true;
    this.labService.submitLab(this.labId, this.submissionDetails).subscribe({
      next: () => {
        this.toastr.success('🎉 Correct flag! Challenge solved!');
        this.submissionDetails = '';
        this.loadLabDetails();
        this.submitting = false;
      },
      error: (err) => {
        this.toastr.error(err.error?.message || 'Failed to submit solution');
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
      error: (err) => {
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
      },
      error: (err) => {
        this.machineStarting = false;
        this.toastr.error(err.error?.message || 'Failed to start machine');
      }
    });
  }

  handleStopMachine() {
    if (!this.labId) return;
    this.machineStopping = true;
    this.labService.stopLab(this.labId).subscribe({
      next: () => {
        this.machineRunning = false;
        this.machineStopping = false;
        this.machineIp = '';
        this.machinePort = 0;
        this.toastr.success('Challenge machine stopped.');
      },
      error: (err) => {
        this.machineStopping = false;
        this.toastr.error('Failed to stop machine');
      }
    });
  }

  getMachineUrl(): string {
    return `http://${this.machineIp}:${this.machinePort}`;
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
