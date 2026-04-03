export type SupportRequestStatus =
  | 'Open'
  | 'InProgress'
  | 'Resolved'
  | 'Closed';

export interface SupportRequestListItemDto {
  supportRequestId: number;
  subject: string;
  status: SupportRequestStatus;
  createdAt: string;
  updatedAt: string | null;
  repliesCount: number;
}

export interface AdminSupportRequestListItemDto {
  supportRequestId: number;
  subject: string;
  status: SupportRequestStatus;
  createdAt: string;
  updatedAt: string | null;
  repliesCount: number;
  createdByUserId: number;
  createdByName: string;
}

export interface SupportReplyDto {
  supportReplyId: number;
  message: string;
  sentAt: string;
  sentByFullName: string;
  sentByRole: string;
}

export interface SupportRequestAuditTrailDto {
  auditTrailId: number;
  actionType: string;
  fieldName: string | null;
  oldValue: string | null;
  newValue: string | null;
  changedAt: string;
  changedByFullName: string;
  changedByRole: string;
}

export interface SupportRequestDetailsDto {
  supportRequestId: number;
  subject: string;
  description: string;
  status: SupportRequestStatus;
  createdAt: string;
  updatedAt: string | null;
  createdByFullName: string;
  createdByRole: string;
  replies: SupportReplyDto[];
  auditTrail: SupportRequestAuditTrailDto[];
}

export interface PageResult<T> {
  total: number;
  items: T;
}

export interface GetMySupportRequestsParams {
  status?: SupportRequestStatus | '';
  search?: string;
  fromDate?: string | null;
  toDate?: string | null;
  hasReplies?: boolean | null;
  page?: number;
  pageSize?: number;
}

export interface GetAllSupportRequestsParams {
  status?: SupportRequestStatus | '';
  search?: string;
  createdByUserId?: number | null;
  fromDate?: string | null;
  toDate?: string | null;
  page?: number;
  pageSize?: number;
}

export interface CreateSupportRequestDto {
  subject: string;
  description: string;
}

export interface CreateSupportRequestResponse {
  id: number;
}

export interface CreateSupportReplyDto {
  message: string;
}

export interface CreateSupportReplyResponse {
  id: number;
}

export interface UpdateSupportRequestStatusDto {
  status: number;
}