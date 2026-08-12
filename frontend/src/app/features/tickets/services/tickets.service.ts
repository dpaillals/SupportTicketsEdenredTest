import { HttpClient, HttpParams } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { environment } from "../../../../environments/environment";
import {
  CommentResponse,
  CreateCommentRequest,
  CreateTicketRequest,
  PagedResult,
  TicketQuery,
  TicketResponse,
  UpdateTicketStatusRequest,
  UpdateCommentRequest
} from "../models/ticket.models";

@Injectable({ providedIn: "root" })
export class TicketsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/tickets`;

  getTickets(query: TicketQuery): Observable<PagedResult<TicketResponse>> {
    let params = new HttpParams()
      .set("page", query.page)
      .set("pageSize", query.pageSize);

    if (query.q) params = params.set("q", query.q);
    if (query.status !== undefined) params = params.set("status", query.status);
    if (query.priority !== undefined) params = params.set("priority", query.priority);

    return this.http.get<PagedResult<TicketResponse>>(this.baseUrl, { params });
  }

  getTicketById(id: string): Observable<TicketResponse> {
    return this.http.get<TicketResponse>(`${this.baseUrl}/${id}`);
  }

  createTicket(payload: CreateTicketRequest): Observable<TicketResponse> {
    return this.http.post<TicketResponse>(this.baseUrl, payload);
  }

  updateTicketStatus(id: string, payload: UpdateTicketStatusRequest): Observable<TicketResponse> {
    return this.http.patch<TicketResponse>(`${this.baseUrl}/${id}/status`, payload);
  }

  getComments(ticketId: string): Observable<CommentResponse[]> {
    return this.http.get<CommentResponse[]>(`${this.baseUrl}/${ticketId}/comments`);
  }

  createComment(ticketId: string, payload: CreateCommentRequest): Observable<CommentResponse> {
    return this.http.post<CommentResponse>(`${this.baseUrl}/${ticketId}/comments`, payload);
  }

  updateComment(ticketId: string, commentId: string, payload: UpdateCommentRequest): Observable<CommentResponse> {
    return this.http.put<CommentResponse>(`${this.baseUrl}/${ticketId}/comments/${commentId}`, payload);
  }

  deleteComment(ticketId: string, commentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${ticketId}/comments/${commentId}`);
  }
}
