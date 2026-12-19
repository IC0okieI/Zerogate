import { inject, Injectable } from '@angular/core';
import { BackendService } from './backend.service';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private backendService = inject(BackendService);

  constructor() {}


  async isAuthenticated(): Promise<boolean> {
    const res = await this.backendService.loginStatus();
    if (res.success && res.data) {
      return true;
    }
    else {
      // try to refresh token once
      const refreshRes = await this.backendService.refresh();
      if (refreshRes.success) {
        console
        // after refreshing token, check login status again
        const retryRes = await this.backendService.loginStatus();
        if (retryRes.success && retryRes.data) {
          return true;
        }
      }
      else {
        console.log('Token refresh failed');
      }
    }

    return false;
  }    
}
