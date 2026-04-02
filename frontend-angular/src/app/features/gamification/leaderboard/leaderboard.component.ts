import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import {
  lucideTrophy,
  lucideAward,
  lucideFlame,
  lucideTarget,
  lucideUser
} from '@ng-icons/lucide';
import { environment } from '../../../../environments/environment';

interface LeaderboardUser {
  userId: number;
  name: string;
  profilePhoto: string | null;
  points: number;
  completedRooms: number;
  streak: number;
  badges: any[];
}

import { UserMiniProfileCardComponent } from '../../../shared/components/user-mini-profile-card/user-mini-profile-card.component';

@Component({
  selector: 'app-leaderboard',
  standalone: true,
  imports: [CommonModule, NgIconComponent, UserMiniProfileCardComponent],
  templateUrl: './leaderboard.component.html',
  styleUrl: './leaderboard.component.css',
  viewProviders: [provideIcons({
    lucideTrophy,
    lucideAward,
    lucideFlame,
    lucideTarget,
    lucideUser
  })]
})
export class LeaderboardComponent implements OnInit {
  leaderboard: LeaderboardUser[] = [];
  loading = true;
  selectedUsername: string | null = null;

  constructor(private http: HttpClient) { }

  ngOnInit() {
    this.loadLeaderboard();
  }

  openMiniProfile(username: string) {
    this.selectedUsername = username;
  }

  closeMiniProfile() {
    this.selectedUsername = null;
  }

  loadLeaderboard() {
    this.http.get<LeaderboardUser[]>(`${environment.apiUrl}/gamification/leaderboard`)
      .subscribe({
        next: (data) => {
          this.leaderboard = data;
          this.loading = false;
        },
        error: (err) => {
          console.error(err);
          this.loading = false;
        }
      });
  }
}
