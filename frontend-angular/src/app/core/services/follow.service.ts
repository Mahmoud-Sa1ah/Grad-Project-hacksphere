import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface MiniProfile {
    userId: number;
    name: string;
    bio: string | null;
    profilePhoto: string | null;
    role: string;
    points: number;
    completedRooms: number;
    streak: number;
    followerCount: number;
    followingCount: number;
    isFollowing: boolean;
    githubUrl: string | null;
    twitterUrl: string | null;
    linkedinUrl: string | null;
    websiteUrl: string | null;
    badges: { badgeId: number; name: string; iconUrl: string | null }[];
}

@Injectable({
    providedIn: 'root'
})
export class FollowService {
    private apiUrl = `${environment.apiUrl}/users`;

    constructor(private http: HttpClient) { }

    getMiniProfile(userId: number): Observable<MiniProfile> {
        return this.http.get<MiniProfile>(`${this.apiUrl}/${userId}/mini-profile`);
    }

    getMiniProfileByUsername(username: string): Observable<MiniProfile> {
        return this.http.get<MiniProfile>(`${this.apiUrl}/public/${username}`);
    }

    follow(userId: number): Observable<any> {
        return this.http.post(`${this.apiUrl}/${userId}/follow`, {});
    }

    unfollow(userId: number): Observable<any> {
        return this.http.delete(`${this.apiUrl}/${userId}/follow`);
    }
}
