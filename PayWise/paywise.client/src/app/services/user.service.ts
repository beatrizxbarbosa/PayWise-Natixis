import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { filter, map, tap } from 'rxjs/operators';
import { UserProfile } from '../models/userprofile';
import { UpdateUserRequest } from '../auth/components/register/model/user';
import { UserStatus } from '../auth/components/register/enum/user-status.enum';
import { UserRole } from '../auth/components/register/enum/user-role.enum';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private apiUrl = 'https://localhost:61311/api/User';

  constructor(private http: HttpClient) {}

  private _userProfile = new BehaviorSubject<UserProfile | null>(null);
  public readonly userProfile$ = this._userProfile.asObservable();

  public readonly currentUserId$: Observable<number | null> =
    this.userProfile$.pipe(
      map((profile) => (profile ? profile.userId : null)),
      filter((userId): userId is number => userId !== null)
    );

  getUserProfile(): Observable<UserProfile> {
    return this.http
      .get<UserProfile>(`${this.apiUrl}/profile`)
      .pipe(tap((profile) => this._userProfile.next(profile)));
  }

  getUserId(): Observable<number> {
    const currentProfile = this._userProfile.getValue();
    if (currentProfile && currentProfile.userId) {
      return of(currentProfile.userId);
    } else {
      return this.getUserProfile().pipe(map((profile) => profile.userId));
    }
  }

  getUsers(): Observable<UserProfile[]> {
    return this.http.get<UserProfile[]>(`${this.apiUrl}/`)
      .pipe(
        tap((users) => {
          return users;
        })
      );
  }

  updateUserProfile(userId: number, payload: Partial<UpdateUserRequest>): Observable<UserProfile> {
    return this.http.put<UserProfile>(`${this.apiUrl}/profile/${userId}`, payload)
      .pipe(
        tap((updatedUser) => {
          this._userProfile.next(updatedUser);
        })
      );
  }

  updateUserStatus(userId: number, userStatus: UserStatus): Observable<UserProfile> {
    return this.http.post<UserProfile>(`${this.apiUrl}/status/${userId}`, { userStatus })
      .pipe(
        tap((updatedUser) => {
          this._userProfile.next(updatedUser);
        })
      );
  }

  updateUserRole(userId: number, userRole: UserRole): Observable<UserProfile> {
    return this.http.put<UserProfile>(`${this.apiUrl}/profile/${userId}`, { userRole })
      .pipe(
        tap((updatedUser) => {
          this._userProfile.next(updatedUser);
        })
      );
  }

  blockUser(userId: number): Observable<UserProfile> {
    return this.http.post<UserProfile>(`${this.apiUrl}/profile/${userId}`, { userStatus: UserStatus.Blocked })
      .pipe(
        tap((updatedUser) => {
          this._userProfile.next(updatedUser);
        })
      );
  }
}
