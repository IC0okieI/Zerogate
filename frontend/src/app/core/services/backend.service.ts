import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';
import { BackendResult } from '../models/backendResult';

@Injectable({
  providedIn: 'root',
})
export class BackendService {
  private http = inject(HttpClient);

  private readonly MAX_RETRIES = 3;

  constructor(private router: Router) {}

  async login(username: string, password: string): Promise<BackendResult<null>> {
    const body = {
      username: username,
      password: password,
    };

    return await this.post<null>('auth/login', body, false);
  }

  async refresh(): Promise<BackendResult<null>> {
    return await this.post<null>('auth/refresh', null, false);
  }

  async loginStatus(): Promise<BackendResult<null>> {
    return await this.get<null>('auth/status', false);
  }

  async get<T>(endpoint: string, retry = true, tries = 0): Promise<BackendResult<T>> {
    try {
      let result = await firstValueFrom(
        this.http.get(environment.apiUrl + endpoint, { withCredentials: true }),
      );

      return result as BackendResult<T>;
    } catch (error: any) {
      // if error is 401 Unauthorized, try to refresh token and retry request
      if (error.status === 401 && retry && tries < this.MAX_RETRIES) {
        await this.refresh();
        return await this.get<T>(endpoint, true, tries + 1);
      } else if (tries >= this.MAX_RETRIES) {
        console.log('Max retries reached for ' + endpoint + '. Redirecting to login.');
        this.router.navigate(['/login']);

        let result: BackendResult<T> = {
          success: false,
          error: 'Max retries reached for ' + endpoint + '. Redirecting to login.',
        };
        return result;
      }

      console.error('Error fetching data from ' + endpoint + ':', error);
      let result: BackendResult<T> = {
        success: false,
        error: 'Error fetching data from ' + endpoint,
      };

      return result;
    }
  }

  async post<T>(endpoint: string, body: any, retry = true, tries = 0): Promise<BackendResult<T>> {
    try {
      let result = await firstValueFrom(
        this.http.post(environment.apiUrl + endpoint, body, { withCredentials: true }),
      );

      return result as BackendResult<T>;
    } catch (error: any) {
      // if error is 401 Unauthorized, try to refresh token and retry request
      if (error.status === 401 && retry && tries < this.MAX_RETRIES) {
        await this.refresh();
        return await this.post<T>(endpoint, body, true, tries + 1);
      } else if (tries >= this.MAX_RETRIES) {
        console.log('Max retries reached for ' + endpoint + '. Redirecting to login.');
        this.router.navigate(['/login']);

        let result: BackendResult<T> = {
          success: false,
          error: 'Max retries reached for ' + endpoint + '. Redirecting to login.',
        };
        return result;
      }

      console.error('Error posting data to ' + endpoint + ':', error);
      let result: BackendResult<T> = {
        success: false,
        error: 'Error posting data to ' + endpoint,
      };

      return result;
    }
  }

  async put<T>(endpoint: string, body: any, retry = true, tries = 0): Promise<BackendResult<T>> {
    try {
      let result = await firstValueFrom(
        this.http.put(environment.apiUrl + endpoint, body, { withCredentials: true }),
      );

      return result as BackendResult<T>;
    } catch (error: any) {
      // if error is 401 Unauthorized, try to refresh token and retry request
      if (error.status === 401 && retry && tries < this.MAX_RETRIES) {
        await this.refresh();
        return await this.put<T>(endpoint, body, true, tries + 1);
      } else if (tries >= this.MAX_RETRIES) {
        console.log('Max retries reached for ' + endpoint + '. Redirecting to login.');
        this.router.navigate(['/login']);

        let result: BackendResult<T> = {
          success: false,
          error: 'Max retries reached for ' + endpoint + '. Redirecting to login.',
        };
        return result;
      }

      console.error('Error updating data at ' + endpoint + ':', error);
      let result: BackendResult<T> = {
        success: false,
        error: 'Error updating data at ' + endpoint,
      };

      return result;
    }
  }

  async delete<T>(endpoint: string, retry = true, tries = 0): Promise<BackendResult<T>> {
    try {
      let result = await firstValueFrom(
        this.http.delete(environment.apiUrl + endpoint, { withCredentials: true }),
      );

      return result as BackendResult<T>;
    } catch (error: any) {
      // if error is 401 Unauthorized, try to refresh token and retry request
      if (error.status === 401 && retry && tries < this.MAX_RETRIES) {
        await this.refresh();
        return await this.delete<T>(endpoint, true, tries + 1);
      } else if (tries >= this.MAX_RETRIES) {
        console.log('Max retries reached for ' + endpoint + '. Redirecting to login.');
        this.router.navigate(['/login']);

        let result: BackendResult<T> = {
          success: false,
          error: 'Max retries reached for ' + endpoint + '. Redirecting to login.',
        };
        return result;
      }

      console.error('Error deleting data at ' + endpoint + ':', error);
      let result: BackendResult<T> = {
        success: false,
        error: 'Error deleting data at ' + endpoint,
      };

      return result;
    }
  }
}
