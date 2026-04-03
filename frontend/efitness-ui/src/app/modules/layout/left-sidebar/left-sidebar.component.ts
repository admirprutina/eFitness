import {
  Component,
  Input,
  Output,
  EventEmitter,
  AfterViewInit,
  OnChanges,
  SimpleChanges,
  OnInit,
  OnDestroy,
} from '@angular/core';
import { Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { createIcons, icons } from 'lucide';
import { NotificationsApiService } from '../../../api-services/notifications/notification-api.service';

export interface User {
  name: string;
  role: 'member' | 'trainer' | 'admin';
}

interface MenuItem {
  id: string;
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'left-sidebar',
  standalone: false,
  templateUrl: './left-sidebar.component.html',
  styleUrls: ['./left-sidebar.component.css'],
})
export class LeftSidebarComponent
  implements OnInit, AfterViewInit, OnChanges, OnDestroy
{
  @Input() user!: User;
  @Input() activeTab: string = 'dashboard';

  @Output() tabChange = new EventEmitter<string>();
  @Output() logout = new EventEmitter<void>();

  unreadCount = 0;
  private readonly destroy$ = new Subject<void>();

  constructor(
    private notificationsApi: NotificationsApiService,
    public router: Router
  ) {}

  private readonly memberMenuItems: MenuItem[] = [
    { id: 'dashboard', label: 'Dashboard', icon: 'layout-dashboard', route: '/member/dashboard' },
    { id: 'workouts', label: 'Training Plans', icon: 'dumbbell', route: '/member/workouts' },
    { id: 'nutrition', label: 'Nutrition Plans', icon: 'apple', route: '/member/nutrition' },
    { id: 'shop', label: 'Shop', icon: 'shopping-bag', route: '/member/shop/products' },
    { id: 'orders', label: 'My Orders', icon: 'file-text', route: '/member/orders' },
    { id: 'membership', label: 'Membership', icon: 'credit-card', route: '/member/membership' },
    { id: 'messages', label: 'Messages', icon: 'message-square', route: '/member/messages' },
    { id: 'support', label: 'Support', icon: 'life-buoy', route: '/member/support' },
    { id: 'notifications', label: 'Notifications', icon: 'bell', route: '/member/notifications' },
    { id: 'profile', label: 'Profile', icon: 'user', route: '/member/profile' },
  ];

  private readonly trainerMenuItems: MenuItem[] = [
    { id: 'dashboard', label: 'Dashboard', icon: 'layout-dashboard', route: '/trainer/dashboard' },
    { id: 'members', label: 'My Members', icon: 'users', route: '/trainer/members' },
    { id: 'workouts', label: 'Training Plans', icon: 'dumbbell', route: '/trainer/training-plans' },
    { id: 'nutrition', label: 'Nutrition Plans', icon: 'apple', route: '/trainer/nutrition' },
    { id: 'messages', label: 'Messages', icon: 'message-square', route: '/trainer/messages' },
    { id: 'feedback', label: 'Feedback', icon: 'star', route: '/trainer/feedback' },
    { id: 'support', label: 'Support', icon: 'life-buoy', route: '/trainer/support' },
    { id: 'notifications', label: 'Notifications', icon: 'bell', route: '/trainer/notifications' },
    { id: 'profile', label: 'Profile', icon: 'user', route: '/trainer/profile' },
  ];

  private readonly adminMenuItems: MenuItem[] = [
    { id: 'dashboard', label: 'Dashboard', icon: 'layout-dashboard', route: '/admin/dashboard' },
    { id: 'products', label: 'Products', icon: 'package', route: '/admin/products' },
    { id: 'users', label: 'User Management', icon: 'users', route: '/admin/users' },
    { id: 'trainer-assignments', label: 'Trainer Assignments', icon: 'user-check', route: '/admin/trainer-assignments' },
    { id: 'reports', label: 'Reports', icon: 'file-text', route: '/admin/reports' },
    { id: 'activity', label: 'Activity Log', icon: 'activity', route: '/admin/activity' },
    { id: 'support-requests', label: 'Support Requests', icon: 'life-buoy', route: '/admin/support/management' },
    { id: 'notifications', label: 'Notifications', icon: 'bell', route: '/admin/notifications' },
    { id: 'settings', label: 'Settings', icon: 'settings', route: '/admin/settings' },
    { id: 'profile', label: 'Profile', icon: 'user', route: '/admin/profile' },
  ];

  get menuItems(): MenuItem[] {
    if (this.user?.role === 'member') return this.memberMenuItems;
    if (this.user?.role === 'trainer') return this.trainerMenuItems;
    if (this.user?.role === 'admin') return this.adminMenuItems;
    return [];
  }

  get unreadBadgeLabel(): string {
    return this.unreadCount > 99 ? '99+' : `${this.unreadCount}`;
  }

  get roleLabel(): string {
    if (!this.user?.role) return '';
    return this.user.role.charAt(0).toUpperCase() + this.user.role.slice(1);
  }

  ngOnInit(): void {
    this.notificationsApi.unreadCount$
      .pipe(takeUntil(this.destroy$))
      .subscribe((count) => {
        this.unreadCount = count;
      });

    this.notificationsApi.loadUnreadCount().subscribe({
      error: (err) =>
        console.error('Failed to load unread notifications count', err),
    });
  }

  isNotificationsItem(item: MenuItem): boolean {
    return item.id === 'notifications';
  }

  isItemActive(item: MenuItem): boolean {
    return this.router.url.startsWith(item.route);
  }

  onTabChange(item: MenuItem): void {
    this.tabChange.emit(item.route);
  }

  onLogout(): void {
    this.logout.emit();
  }

  ngAfterViewInit(): void {
    createIcons({ icons });
  }

  ngOnChanges(_changes: SimpleChanges): void {
    setTimeout(() => createIcons({ icons }));
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}