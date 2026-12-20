import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [],
  templateUrl: './header.html',
  styleUrl: './header.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppHeader {
  private readonly router = inject(Router);

  readonly showSettingsButton = input(true);
  readonly showBackButton = input(false);

  readonly isDark = signal(this.getInitialTheme() === 'dark');

  openSettings(): void {
    void this.router.navigate(['/settings']);
  }

  goBack(): void {
    void this.router.navigate(['/']);
  }

  logout(): void {
    void this.router.navigate(['/login'], { replaceUrl: true });
  }

  toggleTheme(): void {
    const nextTheme = this.isDark() ? 'light' : 'dark';
    document.documentElement.setAttribute('data-theme', nextTheme);
    this.isDark.set(nextTheme === 'dark');
  }

  private getInitialTheme(): 'light' | 'dark' {
    const explicitTheme = document.documentElement.getAttribute('data-theme');

    if (explicitTheme === 'light' || explicitTheme === 'dark') {
      return explicitTheme;
    }

    return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
  }
}
