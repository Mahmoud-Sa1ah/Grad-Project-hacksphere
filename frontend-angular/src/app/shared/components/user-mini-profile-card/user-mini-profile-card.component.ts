import {
    Component, Input, Output, EventEmitter,
    OnInit, ChangeDetectionStrategy, ChangeDetectorRef
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import {
    lucideX, lucideUserPlus, lucideUserCheck, lucideExternalLink,
    lucideTrophy, lucideFlame, lucideTarget, lucideAward, lucideShare2,
    lucideGithub, lucideTwitter, lucideLinkedin, lucideGlobe
} from '@ng-icons/lucide';

import { FollowService, MiniProfile } from '../../../core/services/follow.service';
import { AuthService } from '../../../core/services/auth.service';
import { getHackerTitle } from '../../../core/utils/hacker-titles';
import { ToastrService } from 'ngx-toastr';

@Component({
    selector: 'app-user-mini-profile-card',
    standalone: true,
    imports: [CommonModule, RouterLink, NgIconComponent],
    templateUrl: './user-mini-profile-card.component.html',
    styleUrl: './user-mini-profile-card.component.css',
    changeDetection: ChangeDetectionStrategy.OnPush,
    viewProviders: [provideIcons({
        lucideX, lucideUserPlus, lucideUserCheck, lucideExternalLink,
        lucideTrophy, lucideFlame, lucideTarget, lucideAward, lucideShare2,
        lucideGithub, lucideTwitter, lucideLinkedin, lucideGlobe
    })]
})
export class UserMiniProfileCardComponent implements OnInit {
    @Input() userId: number | null = null;
    @Input() username: string | null = null;
    @Output() close = new EventEmitter<void>();

    profile: MiniProfile | null = null;
    loading = true;
    followLoading = false;
    currentUserId: number | null = null;

    get hackerTitle() {
        return this.profile ? getHackerTitle(this.profile.completedRooms) : null;
    }

    get isSelf(): boolean {
        return this.currentUserId === this.userId || (this.authService.currentUserValue?.name === this.username && !!this.username);
    }

    constructor(
        private followService: FollowService,
        private authService: AuthService,
        private toastr: ToastrService,
        private cdr: ChangeDetectorRef
    ) { }

    ngOnInit(): void {
        this.currentUserId = this.authService.currentUserValue?.userId ?? null;
        this.loadProfile();
    }

    private loadProfile(): void {
        this.loading = true;
        let obs: Observable<MiniProfile>;

        if (this.username) {
            obs = this.followService.getMiniProfileByUsername(this.username);
        } else if (this.userId) {
            obs = this.followService.getMiniProfile(this.userId);
        } else {
            this.loading = false;
            return;
        }

        obs.subscribe({
            next: (data: MiniProfile) => {
                this.profile = data;
                this.userId = data.userId; // Ensure we have the ID for follow/unfollow
                this.username = data.name; // Ensure we have the username for links
                this.loading = false;
                this.cdr.markForCheck();
            },
            error: () => {
                this.loading = false;
                this.toastr.error('Failed to load profile');
                this.cdr.markForCheck();
            }
        });
    }

    toggleFollow(): void {
        if (!this.profile || this.followLoading) return;
        this.followLoading = true;

        const action = this.profile.isFollowing
            ? this.followService.unfollow(this.userId!)
            : this.followService.follow(this.userId!);

        action.subscribe({
            next: () => {
                if (this.profile) {
                    const wasFollowing = this.profile.isFollowing;
                    this.profile = {
                        ...this.profile,
                        isFollowing: !wasFollowing,
                        followerCount: this.profile.followerCount + (wasFollowing ? -1 : 1)
                    };
                }
                this.followLoading = false;
                this.cdr.markForCheck();
            },
            error: () => {
                this.toastr.error('Action failed. Please try again.');
                this.followLoading = false;
                this.cdr.markForCheck();
            }
        });
    }

    shareBadge(badge: any): void {
        const identifier = this.username || this.userId;
        const url = `${window.location.origin}/profile/${identifier}?badge=${badge.badgeId}`;
        if (navigator.share) {
            navigator.share({ title: `Check out my ${badge.name} badge on HackSphere!`, url });
        } else {
            navigator.clipboard.writeText(url).then(() => {
                this.toastr.success('Badge link copied to clipboard!', '🏆 Share Badge');
            });
        }
    }

    shareProfile(): void {
        const identifier = this.username || this.userId;
        const url = `${window.location.origin}/profile/${identifier}`;
        if (navigator.share) {
            navigator.share({ title: `${this.profile?.name}'s HackSphere Profile`, url });
        } else {
            navigator.clipboard.writeText(url).then(() => {
                this.toastr.success('Profile link copied!', '🔗 Share Profile');
            });
        }
    }

    onBackdropClick(event: MouseEvent): void {
        if ((event.target as HTMLElement).classList.contains('modal-backdrop')) {
            this.close.emit();
        }
    }
}
