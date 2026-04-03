export interface DashboardOverviewDto {
  totalOrders: number;
  totalRevenue: number;
  activeSubscriptions: number;
  totalMembers: number;
  ordersThisMonth: number;
  revenueThisMonth: number;
}

export interface RevenueByDayDto {
  date: string;
  orderCount: number;
  revenue: number;
}

export interface OrdersByStatusDto {
  status: string;
  count: number;
}

export interface SubscriptionsByPlanDto {
  planName: string;
  count: number;
}
