import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface OnboardingStep {
    order: number;
    targetSelector: string;
    title: string;
    message: string;
}

export interface OnboardingData {
    toolName: string;
    welcomeText: string;
    mediaUrl?: string;
    steps: OnboardingStep[];
}

@Injectable({
    providedIn: 'root'
})
export class OnboardingService {
    private apiUrl = '/api/onboarding';

    constructor(private http: HttpClient) { }

    getOnboardingData(toolName: string): Observable<OnboardingData> {
        return this.http.get<OnboardingData>(`${this.apiUrl}/${toolName}`);
    }

    /**
     * Returns a storage key scoped to the current logged-in user.
     * If no user is found, falls back to a guest key.
     */
    private getTourKey(toolName: string): string {
        try {
            const userJson = localStorage.getItem('user');
            const userId = userJson ? JSON.parse(userJson)?.userId : 'guest';
            return `onboarding_seen_${userId}_${toolName}`;
        } catch {
            return `onboarding_seen_guest_${toolName}`;
        }
    }

    hasSeenTour(toolName: string): boolean {
        return localStorage.getItem(this.getTourKey(toolName)) === 'true';
    }

    markTourSeen(toolName: string): void {
        localStorage.setItem(this.getTourKey(toolName), 'true');
    }

    resetTour(toolName: string): void {
        localStorage.removeItem(this.getTourKey(toolName));
    }

    completOnboarding(): Observable<any> {
        return this.http.post(`${this.apiUrl}/complete`, {});
    }
}
