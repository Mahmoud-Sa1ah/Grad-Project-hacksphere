import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { FormsModule } from '@angular/forms';
import {
  lucideTrophy,
  lucideFlame,
  lucideTarget,
  lucideAward,
  lucideShare2,
  lucideSettings,
  lucideMapPin,
  lucideGraduationCap,
  lucideGithub,
  lucideTwitter,
  lucideLinkedin,
  lucideGlobe,
  lucideSave,
  lucideSquarePen,
  lucideUserPlus,
  lucideUserMinus
} from '@ng-icons/lucide';
import { environment } from '../../../environments/environment';
import { ToastrService } from 'ngx-toastr';
import { forkJoin } from 'rxjs';

interface GamificationStats {
  points: number;
  completedRooms: number;
  streak: number;
  rank: number;
  badges: any[];
}

interface CompletedLab {
  resultId: number;
  labId: number;
  completionTime: string;
  aiFeedback: string | null;
  lab: {
    labId: number;
    title: string;
    description: string;
    difficulty: string;
    category: string;
    points: number;
  }
}

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, RouterLink, NgIconComponent, FormsModule],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.css',
  viewProviders: [provideIcons({
    lucideTrophy,
    lucideFlame,
    lucideTarget,
    lucideAward,
    lucideShare2,
    lucideSettings,
    lucideMapPin,
    lucideGraduationCap,
    lucideGithub,
    lucideTwitter,
    lucideLinkedin,
    lucideGlobe,
    lucideSave,
    lucideSquarePen,
    lucideUserPlus,
    lucideUserMinus
  })]
})
export class ProfileComponent implements OnInit {
  stats: GamificationStats | null = null;
  completedLabs: CompletedLab[] = [];
  loading = true;
  activeTab: 'labs' | 'badges' = 'labs';
  userId: number | null = null;
  isMyProfile = true;
  isFollowing = false;
  followerCount = 0;
  followingCount = 0;
  publicUser: any = null;

  // Socials
  isEditingSocials = false;
  socials = {
    githubUrl: '',
    twitterUrl: '',
    linkedinUrl: '',
    websiteUrl: ''
  };

  constructor(
    public authService: AuthService,
    private http: HttpClient,
    private toastr: ToastrService,
    private route: ActivatedRoute
  ) { }

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const username = params.get('username');
      if (username) {
        this.userId = null; // Will be set after fetching public data

        const currentUsername = this.authService.currentUserValue?.name;

        this.isMyProfile = username === currentUsername;
        this.fetchPublicData(username);
      } else {
        this.isMyProfile = true;
        this.userId = this.authService.currentUserValue?.userId || null;
        this.fetchData();
        this.initSocials();
      }
    });
  }

  initSocials() {
    const user = this.authService.currentUserValue;
    if (user) {
      this.socials = {
        githubUrl: (user as any).githubUrl || '',
        twitterUrl: (user as any).twitterUrl || '',
        linkedinUrl: (user as any).linkedinUrl || '',
        websiteUrl: (user as any).websiteUrl || ''
      };
    }
  }

  fetchData() {
    const user = this.authService.currentUserValue;
    if (!user) return;

    const statsReq = this.http.get<GamificationStats>(`${environment.apiUrl}/gamification/my-stats`);
    const labsReq = this.http.get<CompletedLab[]>(`${environment.apiUrl}/labs/results`);
    // Also fetch user to get latest follow counts
    const userReq = this.http.get<any>(`${environment.apiUrl}/users/me`);

    forkJoin([statsReq, labsReq, userReq]).subscribe({
      next: ([statsRes, labsRes, userRes]) => {
        this.stats = statsRes;
        this.followerCount = userRes.followerCount || 0;
        this.followingCount = userRes.followingCount || 0;

        // Deduplicate labs
        const uniqueLabs = labsRes.reduce((acc: CompletedLab[], current: CompletedLab) => {
          if (!acc.find(item => item.labId === current.labId)) {
            acc.push(current);
          }
          return acc;
        }, []);
        this.completedLabs = uniqueLabs;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  fetchPublicData(username: string) {
    this.loading = true;

    this.http.get<any>(`${environment.apiUrl}/users/public/${username}`).subscribe({
      next: (profileRes) => {
        this.publicUser = profileRes;
        this.userId = profileRes.userId; // Now we have the ID for subsequent calls
        this.isFollowing = profileRes.isFollowing;
        this.followerCount = profileRes.followerCount;
        this.followingCount = profileRes.followingCount;

        // Map stats from mini-profile
        this.stats = {
          points: profileRes.points,
          completedRooms: profileRes.completedRooms,
          streak: profileRes.streak,
          rank: profileRes.rank || 0,
          badges: profileRes.badges || []
        };

        // Map socials
        this.socials = {
          githubUrl: profileRes.githubUrl || '',
          twitterUrl: profileRes.twitterUrl || '',
          linkedinUrl: profileRes.linkedinUrl || '',
          websiteUrl: profileRes.websiteUrl || ''
        };

        // Fetch labs using the ID we just got
        this.http.get<CompletedLab[]>(`${environment.apiUrl}/labs/results/${this.userId}`).subscribe({
          next: (labsRes) => {
            this.completedLabs = labsRes;
            this.loading = false;
          },
          error: () => {
            this.completedLabs = [];
            this.loading = false;
          }
        });
      },
      error: () => {
        this.toastr.error('User not found');
        this.loading = false;
      }
    });
  }

  toggleFollow() {
    if (!this.userId) return;

    const method = this.isFollowing ? 'delete' : 'post';
    this.http.request(method, `${environment.apiUrl}/users/${this.userId}/follow`, {}).subscribe({
      next: () => {
        this.isFollowing = !this.isFollowing;
        this.followerCount += this.isFollowing ? 1 : -1;
        this.toastr.success(this.isFollowing ? 'Following user' : 'Unfollowed user');
      },
      error: () => this.toastr.error('Operation failed')
    });
  }

  toggleEditSocials() {
    this.isEditingSocials = !this.isEditingSocials;
    if (!this.isEditingSocials) {
      this.initSocials(); // Reset if canceled
    }
  }

  updateSocials() {
    this.http.post(`${environment.apiUrl}/users/update-socials`, this.socials).subscribe({
      next: () => {
        this.toastr.success('Social profile updated');
        this.isEditingSocials = false;
        // Update local user state
        const user = this.authService.currentUserValue;
        if (user) {
          (user as any).githubUrl = this.socials.githubUrl;
          (user as any).twitterUrl = this.socials.twitterUrl;
          (user as any).linkedinUrl = this.socials.linkedinUrl;
          (user as any).websiteUrl = this.socials.websiteUrl;
          localStorage.setItem('currentUser', JSON.stringify(user));
        }
      },
      error: () => this.toastr.error('Failed to update socials')
    });
  }

  getHackerTitle(): string {
    const count = this.completedLabs.length;
    if (count === 0) return 'Newbie';
    if (count <= 2) return 'Script Kiddie';
    if (count <= 5) return 'Code Cracker';
    if (count <= 9) return 'Security Analyst';
    if (count <= 14) return 'Infiltration Specialist';
    if (count <= 19) return 'Cyber Vanguard';
    if (count <= 25) return 'Ghost Protocol';
    return 'Elite Hacker';
  }

  shareBadge(badge: any) {
    const text = `I just earned the ${badge.name} badge on CyberHub! 🛡️💻\n\n${badge.description}\nJoin me at: ${window.location.origin}`;
    if (navigator.share) {
      navigator.share({
        title: 'Earned a new badge!',
        text: text,
        url: window.location.href
      }).catch(err => console.error('Error sharing:', err));
    } else {
      navigator.clipboard.writeText(text).then(() => {
        this.toastr.success('Badge info copied to clipboard!');
      });
    }
  }

  shareProfile() {
    const text = `Check out my hacking profile on CyberHub! 🛡️💻\n\nJoin me at: ${window.location.origin}`;
    const url = window.location.href;
    if (navigator.share) {
      navigator.share({
        title: 'My Hacking Profile',
        text: text,
        url: url
      }).catch(err => console.error('Error sharing:', err));
    } else {
      navigator.clipboard.writeText(`${text}\n${url}`).then(() => {
        this.toastr.success('Profile link copied to clipboard!');
      });
    }
  }

  setActiveTab(tab: 'labs' | 'badges') {
    this.activeTab = tab;
  }
}
