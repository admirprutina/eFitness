import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

import { AuthService } from '../../../core/services/auth/auth-service';
import { User } from '../left-sidebar/left-sidebar.component';

@Component({
  selector: 'app-main-layout',
  standalone: false,
  templateUrl: './main-layout.component.html',
  styleUrls: ['./main-layout.component.css'],
})
export class MainLayoutComponent implements OnInit {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  currentUser: User = {
    name: 'User',
    role: 'member',
  };

  activeTab: string = 'dashboard';

  ngOnInit(): void {
    this.currentUser = {
      name: this.authService.getFullName(),
      role: this.authService.getRoleKey(),
    };

    this.syncActiveTabFromCurrentUrl();
  }

  onTabChange(route: string): void {
    this.activeTab = this.extractTabIdFromRoute(route);
    this.router.navigate([route]);
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/auth/login']);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('accessToken');
  }

  private syncActiveTabFromCurrentUrl(): void {
    this.activeTab = this.extractTabIdFromRoute(this.router.url);
  }

  private extractTabIdFromRoute(routeOrUrl: string): string {
    const parts = (routeOrUrl || '')
      .split('?')[0]
      .split('#')[0]
      .split('/')
      .filter(Boolean);

    if (parts.length === 0) return 'dashboard';

    const last = parts[parts.length - 1];

    if (last === 'member' || last === 'trainer' || last === 'admin') return 'dashboard';

    return last;
  }
}