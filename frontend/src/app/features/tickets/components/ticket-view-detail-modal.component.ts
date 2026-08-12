import { CommonModule } from "@angular/common";
import { Component, inject } from "@angular/core";
import { FormBuilder, ReactiveFormsModule, Validators } from "@angular/forms";
import { CommentResponse, CreateCommentRequest, Priority, TicketResponse, TicketStatus } from "../models/ticket.models";
import { TicketsService } from "../services/tickets.service";

@Component({
  selector: "ticket-view-detail-modal",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: "./ticket-view-detail-modal.component.html",
  styleUrl: "./ticket-view-detail-modal.component.css"
})
export class TicketViewDetailModalComponent {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(TicketsService);

  active = false;
  loading = false;
  commentsLoading = false;
  savingStatus = false;
  savingComment = false;
  ticketId = "";
  ticket: TicketResponse | null = null;
  comments: CommentResponse[] = [];

  readonly statusForm = this.fb.nonNullable.group({
    status: [{ value: TicketStatus.Open, disabled: true }, Validators.required]
  });

  readonly commentForm = this.fb.nonNullable.group({
    text: ["", [Validators.required, Validators.minLength(2), Validators.maxLength(1000)]]
  });

  show(ticketId: string): void {
    this.resetState();
    this.ticketId = ticketId;
    this.active = true;
    this.loading = true;

    this.service.getTicketById(ticketId).subscribe({
      next: ticket => {
        this.ticket = ticket;
        this.statusForm.reset({ status: ticket.status });
        if (this.isReadOnly(ticket)) {
          this.statusForm.disable();
          this.commentForm.disable();
        } else {
          this.statusForm.enable();
          this.commentForm.enable();
        }
        this.loadComments();
      },
      error: () => {
        this.loading = false;
        this.active = false;
      }
    });
  }

  updateStatus(): void {
    if (!this.ticketId || this.statusForm.invalid || this.statusForm.disabled) {
      return;
    }

    this.savingStatus = true;
    this.service.updateTicketStatus(this.ticketId, this.statusForm.getRawValue()).subscribe({
      next: ticket => {
        this.ticket = ticket;
        this.statusForm.reset({ status: ticket.status });
        if (this.isReadOnly(ticket)) {
          this.statusForm.disable();
          this.commentForm.disable();
        }
      },
      error: () => {
        this.savingStatus = false;
      },
      complete: () => {
        this.savingStatus = false;
      }
    });
  }

  addComment(): void {
    if (!this.ticketId || this.commentForm.invalid || this.commentForm.disabled) {
      this.commentForm.markAllAsTouched();
      return;
    }

    this.savingComment = true;
    const payload: CreateCommentRequest = this.commentForm.getRawValue();

    this.service.createComment(this.ticketId, payload).subscribe({
      next: () => {
        this.commentForm.reset({ text: "" });
        this.loadComments();
      },
      error: () => {
        this.savingComment = false;
      },
      complete: () => {
        this.savingComment = false;
      }
    });
  }

  loadComments(): void {
    this.commentsLoading = true;
    this.service.getComments(this.ticketId).subscribe({
      next: res => this.comments = res,
      complete: () => {
        this.commentsLoading = false;
        this.loading = false;
      },
      error: () => {
        this.commentsLoading = false;
        this.loading = false;
      }
    });
  }

  close(): void {
    this.active = false;
    this.resetState();
  }

  priorityText(value: Priority): string {
    return Priority[value];
  }

  statusText(value: TicketStatus): string {
    return TicketStatus[value];
  }

  private resetState(): void {
    this.loading = false;
    this.commentsLoading = false;
    this.savingStatus = false;
    this.savingComment = false;
    this.ticketId = "";
    this.ticket = null;
    this.comments = [];
    this.statusForm.reset({ status: TicketStatus.Open });
    this.statusForm.disable();
    this.commentForm.reset({ text: "" });
    this.commentForm.disable();
  }

  private isReadOnly(ticket: TicketResponse): boolean {
    return ticket.status === TicketStatus.Resolved || ticket.priority === Priority.Critical;
  }
}
