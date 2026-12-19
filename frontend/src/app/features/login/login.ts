import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { Router } from '@angular/router';
import { BackendService } from '../../core/services/backend.service';

export enum LoginUiState {
  Idle = 0,
  Loading = 1,
  Success = 2,
  Failure = 3,
}

@Component({
  selector: 'login-component',
  imports: [],
  templateUrl: './login.html',
  styleUrl: './login.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoginComponent {
  readonly uiState = signal<LoginUiState>(LoginUiState.Idle);
  readonly LoginUiState = LoginUiState;

  constructor(
    private backendService: BackendService,
    private router: Router,
  ) {}

  async login(event?: Event): Promise<void> {
    event?.preventDefault();

    if (this.uiState() === LoginUiState.Loading || this.uiState() === LoginUiState.Success) {
      return;
    }

    this.uiState.set(LoginUiState.Loading);

    const usernameInput = document.getElementById('username') as HTMLInputElement | null;
    const passwordInput = document.getElementById('password') as HTMLInputElement | null;

    if (!usernameInput || !passwordInput) {
      this.uiState.set(LoginUiState.Failure);
      return;
    }

    const startedAt = Date.now();
    const result = await this.backendService.login(usernameInput.value, passwordInput.value);
    const remaining = 1000 - (Date.now() - startedAt);

    if (remaining > 0) {
      await new Promise<void>((resolve) => setTimeout(resolve, remaining));
    }

    if (result.success) {
      this.uiState.set(LoginUiState.Success);
      console.log('Login successful, navigating to home page.');
      this.router.navigate(['/']);

    } else {
      this.uiState.set(LoginUiState.Failure);
    }

    return;
  }
}
