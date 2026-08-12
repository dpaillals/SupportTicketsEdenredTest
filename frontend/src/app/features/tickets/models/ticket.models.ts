export enum Priority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3
}

export enum TicketStatus {
  Open = 0,
  InProgress = 1,
  Resolved = 2,
  Closed = 3
}

export interface TicketResponse {
  id: string;
  title: string;
  description: string;
  priority: Priority;
  status: TicketStatus;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
  commentsCount: number;
}

export interface CommentResponse {
  id: string;
  ticketId: string;
  text: string;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
}

export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface TicketQuery {
  status?: TicketStatus;
  priority?: Priority;
  q?: string;
  page: number;
  pageSize: number;
}

export interface CreateTicketRequest {
  title: string;
  description: string;
  priority: Priority;
}

export interface UpdateTicketStatusRequest {
  status: TicketStatus;
}

export interface CreateCommentRequest {
  text: string;
}

export interface UpdateCommentRequest {
  text: string;
}
