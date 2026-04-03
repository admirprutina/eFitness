export type NotificationCategory =
  | 'System'
  | 'Membership'
  | 'Shop'
  | 'Workout'
  | 'Nutrition'
  | 'Promotion'
  | 'Other';

export type NotificationPriority = 'Low' | 'Normal' | 'High';

export interface NotificationListItemDto {
  notificationId: number;
  title: string;
  message: string;
  sentAt: string;
  isRead: boolean;
  category: NotificationCategory;
  priority: NotificationPriority;
  actionUrl: string | null;
}

export interface PageResult<T> {
  total: number;
  items: T;
}

export interface GetMyNotificationsParams {
  filter?: 'all' | 'unread';
  page?: number;
  pageSize?: number;
}