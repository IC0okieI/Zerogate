import { Routes } from '@angular/router';
import { MainLayoutComponent } from './features/main/main';
import { AuthGuard } from './core/guards/auth.guard';
import { LoginComponent } from './features/login/login';
import { SettingsComponent } from './features/settings/settings';

export const routes: Routes = [
    {
        path: '',
        component: MainLayoutComponent,
        canActivate: [AuthGuard]
    },
    {
        path: 'login',
        component: LoginComponent
    },
    {
        path: 'settings',
        component: SettingsComponent,
        canActivate: [AuthGuard]
    }
];
