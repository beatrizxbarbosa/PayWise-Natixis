import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { filter, map, tap } from 'rxjs/operators';
import { UserProfile } from '../models/userprofile';
import { User } from '../auth/components/register/model/user';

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

  getUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.apiUrl}/`)
      .pipe(
        tap((users) => {
          return users;
        })
      );
  }
}
