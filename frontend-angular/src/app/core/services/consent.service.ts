import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap, catchError, of } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ConsentService {
  private readonly CONSENT_KEY = 'hasConsented_v1';
  private apiUrl = `${environment.apiUrl}/policy-consent`;

  // BehaviorSubject to broadcast consent state across the app
  private consentState = new BehaviorSubject<boolean>(this.getInitialState());
  public hasConsented$ = this.consentState.asObservable();

  constructor(private http: HttpClient) { }

  /**
   * Initialize state from LocalStorage. 
   * If they are guests and clicked Accept, this is true.
   */
  private getInitialState(): boolean {
    return localStorage.getItem(this.CONSENT_KEY) === 'true';
  }

  /**
   * Called primarily when a user logs in (e.g. from AuthService).
   * Checks if the user has accepted the policy in the database.
   * If NOT, it resets the LocalStorage so the banner appears again.
   */
  public checkServerConsentStatus(): Observable<any> {
    return this.http.get<{ hasConsented: boolean }>(`${this.apiUrl}/status`).pipe(
      tap(response => {
        if (response.hasConsented) {
          this.setLocalConsent();
        } else {
          // If the server says they haven't consented, revoke local consent so banner shows
          this.revokeLocalConsent();
        }
      }),
      catchError(err => {
        console.error('Failed to check consent status', err);
        return of({ hasConsented: false });
      })
    );
  }

  /**
   * Called when the user clicks 'Accept All' on the banner.
   */
  public acceptConsent(isLoggedIn: boolean): Observable<any> {
    this.setLocalConsent();

    if (isLoggedIn) {
      // Sync with server if they are logged in
      return this.http.post(`${this.apiUrl}/accept`, {}).pipe(
        catchError(err => {
          console.error('Failed to sync consent to server', err);
          return of(null);
        })
      );
    }

    // If guest, resolving immediately is fine
    return of({ success: true });
  }

  private setLocalConsent() {
    localStorage.setItem(this.CONSENT_KEY, 'true');
    this.consentState.next(true);
  }

  private revokeLocalConsent() {
    localStorage.removeItem(this.CONSENT_KEY);
    this.consentState.next(false);
  }

  /**
   * Sync consent from server after a successful login.
   * Exposed as a public helper so AuthService can just call it.
   */
  public syncConsentOnLogin() {
    this.checkServerConsentStatus().subscribe();
  }
}
