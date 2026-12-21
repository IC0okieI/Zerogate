import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AssetStatusMenuComponent } from './shared/components/asset-status-menu/asset-status-menu';

@Component({
  imports: [AssetStatusMenuComponent, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Zerogate');
}
