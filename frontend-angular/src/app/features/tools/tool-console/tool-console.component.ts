import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { ToolService } from '../tool.service';
import { SignalRService } from '../../../core/services/signalr.service';
import { ReportService } from '../../reports/report.service';
import { AuthService } from '../../../core/services/auth.service';
import { OnboardingService, OnboardingStep } from '../../../core/services/onboarding.service';
import { OnboardingTourComponent } from '../../../shared/components/onboarding-tour/onboarding-tour.component';
import { Tool } from '../../../core/models/tool.model';
import { ToolConfig, TOOL_CONFIGS, DEFAULT_CONFIG } from '../../../core/models/tool-config.model';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import {
  lucideArrowLeft,
  lucideShield,
  lucideActivity,
  lucideSearch,
  lucideEye,
  lucideLock,
  lucideTriangleAlert,
  lucideTerminal,
  lucideZap,
  lucideDatabase,
  lucidePlay,
  lucideGlobe,
  lucideHash,
  lucideWifi,
  lucideKey,
  lucideDownload,
  lucideChevronDown,
  lucideChevronUp
} from '@ng-icons/lucide';

@Component({
  selector: 'app-tool-console',
  standalone: true,
  imports: [CommonModule, FormsModule, NgIconComponent, RouterLink, OnboardingTourComponent],
  templateUrl: './tool-console.component.html',
  styleUrl: './tool-console.component.css',
  viewProviders: [provideIcons({
    lucideArrowLeft,
    lucideShield,
    lucideActivity,
    lucideSearch,
    lucideEye,
    lucideLock,
    lucideTriangleAlert,
    lucideTerminal,
    lucideZap,
    lucideDatabase,
    lucidePlay,
    lucideGlobe,
    lucideHash,
    lucideWifi,
    lucideKey,
    lucideDownload,
    lucideChevronDown,
    lucideChevronUp
  })]
})
export class ToolConsoleComponent implements OnInit, OnDestroy, AfterViewChecked {
  @ViewChild('outputContainer') outputContainer!: ElementRef;

  tool: Tool | null = null;
  config: ToolConfig = DEFAULT_CONFIG;
  target = '';
  scanMode: 'Safe' | 'Verified' = 'Safe';
  scanProfile = 'Default';
  availableProfiles: string[] = ['Default', 'Basic'];
  loading = false;
  currentScanId: number | null = null;
  output: string[] = [];
  toolId: number | null = null;
  aiSummary = '';
  aiNextSteps = '';
  isConsoleExpanded = false;
  scopeValidationMessage = '';
  scopeValidationStatus: 'pending' | 'valid' | 'invalid' = 'pending';
  private isNearBottom = true;

  stats = [
    { label: "Mode", value: "Safe", iconName: "lucideShield", color: "text-green-500", bg: "bg-green-50" },
    { label: "Profile", value: "Default", iconName: "lucideSearch", color: "text-cyan-500", bg: "bg-cyan-50" },
    { label: "Status", value: "Active", iconName: "lucideEye", color: "text-green-500", bg: "bg-green-50" },
    { label: "Security", value: "Hardened", iconName: "lucideLock", color: "text-purple-500", bg: "bg-purple-50" },
  ];

  userRole = '';
  isPro = false;
  isAdmin = false;

  // Onboarding tour
  showOnboarding = false;
  onboardingSteps: OnboardingStep[] = [];
  onboardingWelcome = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private toolService: ToolService,
    private signalRService: SignalRService,
    private toastr: ToastrService,
    private reportService: ReportService,
    private authService: AuthService,
    private onboardingService: OnboardingService
  ) { }

  ngOnInit() {
    this.authService.user$.subscribe(user => {
      if (user) {
        this.userRole = user.role;
        this.isPro = user.role === 'Professional' || user.role === 'Admin';
        this.isAdmin = user.role === 'Admin';
      }
    });

    this.route.paramMap.subscribe(params => {
      const slug = params.get('slug');
      if (slug) {
        this.loadTool(slug);

        // check for scanId
        this.route.queryParams.subscribe(qParams => {
          if (qParams['scanId']) {
            this.currentScanId = +qParams['scanId'];
            this.resumeScan();
          }
        });

        this.setupSignalR();
      }
    });
  }

  resumeScan() {
    if (!this.currentScanId) return;
    this.loading = true;

    // Join the scan group to receive output for this specific scan
    this.signalRService.joinScanGroup(this.currentScanId);

    this.toolService.getScanDetails(this.currentScanId).subscribe({
      next: (scan) => {
        if (scan) {
          this.target = scan.target;
          this.scanProfile = scan.argumentsProfile || 'Default';
          if (scan.rawOutput) {
            this.output = scan.rawOutput.split('\n');
          } else {
            this.output = ['Resuming scan output stream...', '----------------------------------------'];
          }
          if (scan.status === 'Completed' || scan.status === 'Failed' || scan.status === 'Stopped') {
            this.loading = false;
            if (scan.aiSummary) {
              this.aiSummary = scan.aiSummary;
              this.aiNextSteps = scan.nextSteps || '';
            }
          }
          setTimeout(() => this.scrollToBottom(true), 100);
        }
      },
      error: () => {
        this.toastr.error('Failed to load scan details');
        this.loading = false;
      }
    });
  }

  ngAfterViewChecked() {
    if (this.isNearBottom) {
      this.scrollToBottom();
    }
  }

  onScroll(event: any): void {
    const element = event.target;
    const threshold = 50;
    this.isNearBottom = element.scrollHeight - element.scrollTop - element.clientHeight <= threshold;
  }

  ngOnDestroy() {
    // Leave the scan group when navigating away
    if (this.currentScanId) {
      this.signalRService.leaveScanGroup(this.currentScanId);
    }
  }

  setupSignalR() {
    this.signalRService.startLauncherHub({
      onScanOutput: (data: any) => {
        if (data.output) {
          this.output.push(data.output);
        }
      },
      onScanComplete: (data: any) => {
        this.loading = false;
        this.toastr.success('Scan Completed!');
        if (data.summary) {
          this.aiSummary = data.summary;
          this.aiNextSteps = data.nextSteps || '';
        }
      }
    });
  }

  loadTool(slug: string) {
    this.loading = true;

    this.toolService.getTool(slug).subscribe({
      next: (tool) => {
        this.tool = tool;
        this.toolId = tool.toolId;
        this.updateConfig(tool.category);
        this.checkOnboarding(tool.toolName);
        this.loading = false;
      },
      error: () => {
        console.error('Failed to load tool');
        this.toastr.error('Failed to load tool details');
        this.router.navigate(['/tools']);
        this.loading = false;
      }
    });
  }

  private checkOnboarding(toolName: string): void {
    if (this.onboardingService.hasSeenTour(toolName)) return;

    this.onboardingService.getOnboardingData(toolName).subscribe({
      next: (data) => {
        this.onboardingSteps = data.steps;
        this.onboardingWelcome = data.welcomeText;
        // Give the tool console time to stabilize before starting the tour
        setTimeout(() => {
          this.showOnboarding = true;
        }, 1200);
      },
      error: () => {
        // Silently ignore — no onboarding data for this tool
      }
    });
  }

  startOnboardingManual(): void {
    if (this.tool) {
      this.onboardingService.getOnboardingData(this.tool.toolName).subscribe({
        next: (data) => {
          this.onboardingSteps = data.steps;
          this.onboardingWelcome = data.welcomeText;
          this.showOnboarding = false; // Trigger reset
          setTimeout(() => {
            this.showOnboarding = true;
          }, 100);
          this.toastr.info('Restarting guided tour...', 'Onboarding');
        }
      });
    }
  }

  onTourComplete(): void {
    this.showOnboarding = false;
    if (this.tool) {
      this.onboardingService.markTourSeen(this.tool.toolName);
    }
  }

  updateConfig(category: string) {
    if (category.includes("Web")) this.config = TOOL_CONFIGS["Web Security"];
    else if (category.includes("Network")) this.config = TOOL_CONFIGS["Network"];
    else if (category.includes("Recon")) this.config = TOOL_CONFIGS["Reconnaissance"];
    else if (category.includes("Auth") || category.includes("Crypto")) this.config = TOOL_CONFIGS["Auth & Crypto"];
    else if (category.includes("File")) this.config = TOOL_CONFIGS["File Analysis"];
    else if (category.includes("API")) this.config = TOOL_CONFIGS["API Security"];
    else if (category.includes("DevSec")) this.config = TOOL_CONFIGS["DevSecOps"];
    else this.config = DEFAULT_CONFIG;

    // Update stats dynamically
    this.stats = [
      { label: "Mode", value: this.scanMode, iconName: "lucideShield", color: this.config.color, bg: this.config.bg },
      { label: "Profile", value: this.scanProfile, iconName: "lucideSearch", color: "text-cyan-500", bg: "bg-cyan-50" },
      { label: "Status", value: "Active", iconName: "lucideEye", color: "text-green-500", bg: "bg-green-50" },
      { label: "Security", value: "Hardened", iconName: "lucideLock", color: "text-purple-500", bg: "bg-purple-50" },
    ];
  }

  scrollToBottom(force = false) {
    if (!this.isNearBottom && !force) return;
    try {
      if (this.outputContainer) {
        this.outputContainer.nativeElement.scrollTop = this.outputContainer.nativeElement.scrollHeight;
      }
    } catch (err) { }
  }

  handleLaunch() {
    if (!this.target) {
      this.toastr.error('Please enter a target');
      return;
    }

    if (!this.toolId || !this.tool) return;

    // ffuf requires 'FUZZ' keyword in target URL
    if (this.tool.toolName === 'ffuf' && !this.target.includes('FUZZ')) {
      this.toastr.error('ffuf requires the FUZZ keyword in your target URL (e.g., http://target.com/FUZZ)');
      this.output.push('ERROR: Target URL must contain the FUZZ keyword for ffuf to know where to inject wordlist entries.');
      return;
    }

    // Strict Domain Verification Check
    if (this.tool.requiresDomainVerification) {
      const targetStr = this.target.toLowerCase().trim();

      // Check if target has a port — could be a lab (localhost, server IP, or domain)
      // The backend ScopeValidationService handles full validation (server self-recognition,
      // ActiveLabInstances lookup, etc.) so we just need to let port-based targets through.
      const portMatch = targetStr.match(/:(\d+)/);
      const port = portMatch ? parseInt(portMatch[1]) : 0;
      const isPotentialLab = port >= 1024;

      if (isPotentialLab) {
        // Let the backend decide — it checks server addresses + ActiveLabInstances
        this.proceedWithLaunch();
      } else {
        // 2. Check domain verification via backend
        this.toolService.checkDomain(this.target).subscribe({
          next: (res) => {
            if (res.isVerified) {
              this.proceedWithLaunch();
            } else {
              this.toastr.error(`Scanning ${this.target} is restricted. You must verify ownership in your Profile first.`);
              this.output.push(`SECURITY ALERT: ${this.target} is not a verified domain or active lab.`);
            }
          },
          error: () => {
            this.toastr.error('Verification service error. Please try again.');
          }
        });
      }
    } else {
      this.proceedWithLaunch();
    }
  }

  private proceedWithLaunch() {
    this.loading = true;
    this.output = [
      `Initializing ${this.tool?.toolName} in ${this.scanMode} Mode...`,
      `Profile: ${this.scanProfile}`,
      'Validating scope and permissions...',
      '----------------------------------------'
    ];
    setTimeout(() => this.scrollToBottom(true), 0);

    const request: any = {
      toolId: this.toolId,
      target: this.target.trim(),
      scanMode: this.scanMode,
      scanProfile: this.scanProfile
    };

    this.toolService.scanTool(request).subscribe({
      next: (res: any) => {
        if (res && res.scanId) {
          this.currentScanId = res.scanId;
          // Join the scan-specific SignalR group to receive output
          this.signalRService.joinScanGroup(res.scanId);
        }
        this.scopeValidationMessage = 'Target validated. Scan launched.';
        this.scopeValidationStatus = 'valid';
        this.toastr.success('Operation launched successfully!');
      },
      error: (err) => {
        this.loading = false;
        const errorMsg = err.error?.message || err.error || 'Failed to launch tool';
        this.scopeValidationMessage = errorMsg;
        this.scopeValidationStatus = 'invalid';
        this.toastr.error(errorMsg);
        this.output.push(`BLOCKED: ${errorMsg}`);
      }
    });
  }

  handleDownloadReport() {
    if (!this.currentScanId) return;
    this.reportService.downloadReport(this.currentScanId).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `scan-${this.currentScanId}-report.pdf`;
        document.body.appendChild(link);
        link.click();
        link.remove();
        window.URL.revokeObjectURL(url);
        this.toastr.success('Report downloaded successfully');
      },
      error: () => {
        this.toastr.error('Failed to download report');
      }
    });
  }

  handleStop() {
    if (this.currentScanId) {
      this.toolService.stopScan(this.currentScanId).subscribe({
        next: () => {
          this.toastr.info('Scan stopped.');
          this.loading = false;
        },
        error: () => {
          this.toastr.error('Failed to stop scan.');
        }
      });
    } else {
      this.loading = false;
    }
  }

  onScanModeChange(mode: 'Safe' | 'Verified') {
    this.scanMode = mode;
    this.scopeValidationMessage = '';
    this.scopeValidationStatus = 'pending';
    // Reset to basic profiles when switching
    if (mode === 'Safe') {
      this.availableProfiles = ['Default', 'Basic'];
    } else {
      this.availableProfiles = ['Default', 'Basic', 'Deep'];
    }
    this.scanProfile = 'Default';
  }

  toggleConsole() {
    this.isConsoleExpanded = !this.isConsoleExpanded;
    if (this.isConsoleExpanded) {
      setTimeout(() => this.scrollToBottom(), 100);
    }
  }

  goBack() {
    this.router.navigate(['/tools']);
  }

  getTargetPlaceholder(): string {
    if (this.tool?.toolName === 'ffuf') {
      return 'http://target.com/FUZZ';
    }
    return this.config.placeholder;
  }
}
