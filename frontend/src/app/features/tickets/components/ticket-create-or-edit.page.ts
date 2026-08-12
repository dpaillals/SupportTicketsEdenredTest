import { CommonModule } from "@angular/common";
import { Component, EventEmitter, Output, inject } from "@angular/core";
import { FormBuilder, ReactiveFormsModule, Validators } from "@angular/forms";
import Swal from "sweetalert2";
import { Priority, TicketStatus } from "../models/ticket.models";
import { TicketsService } from "../services/tickets.service";

interface DraftComment {
  id: string;
  text: string;
  createdAt: string;
}

@Component({
  selector: "app-ticket-create-or-edit-page",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: "./ticket-create-or-edit.page.html",
  styleUrl: "./ticket-create-or-edit.page.css"
})
export class TicketCreateOrEditPage {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(TicketsService);

  @Output() modalSave = new EventEmitter<void>();

  active = false;
  saving = false;

  comments: DraftComment[] = [];
  editingCommentId: string | null = null;

  readonly ticketForm = this.fb.nonNullable.group({
    title: ["", [Validators.required, Validators.minLength(5), Validators.maxLength(120)]],
    description: ["", [Validators.required, Validators.minLength(10), Validators.maxLength(2000)]],
    priority: [Priority.Medium, [Validators.required]],
    status: [{ value: TicketStatus.Open, disabled: true }, [Validators.required]]
  });

  readonly commentForm = this.fb.nonNullable.group({
    text: ["", [Validators.required, Validators.minLength(2), Validators.maxLength(1000)]]
  });

  readonly editCommentForm = this.fb.nonNullable.group({
    text: ["", [Validators.required, Validators.minLength(2), Validators.maxLength(1000)]]
  });

  show(): void {
    this.resetState();
    this.active = true;
  }

  save(): void {
    if (this.ticketForm.invalid) {
      this.ticketForm.markAllAsTouched();
      return;
    }

    this.saving = true;
    const payload = {
      title: this.ticketForm.controls.title.getRawValue(),
      description: this.ticketForm.controls.description.getRawValue(),
      priority: this.ticketForm.controls.priority.getRawValue(),
      comments: this.comments.map(comment => ({ text: comment.text }))
    };

    this.service.createTicket(payload).subscribe({
      next: () => {
        this.notifySuccessAndClose();
      },
      error: () => {
        this.saving = false;
      }
    });
  }

  addComment(): void {
    if (this.commentForm.invalid) {
      this.commentForm.markAllAsTouched();
      return;
    }

    const text = this.commentForm.getRawValue().text.trim();
    this.comments = [...this.comments, { id: crypto.randomUUID(), text, createdAt: new Date().toISOString() }];
    this.commentForm.reset({ text: "" });
  }

  startEdit(comment: DraftComment): void {
    this.editingCommentId = comment.id;
    this.editCommentForm.patchValue({ text: comment.text });
  }

  cancelEdit(): void {
    this.editingCommentId = null;
    this.editCommentForm.reset({ text: "" });
  }

  saveEdit(comment: DraftComment): void {
    if (this.editCommentForm.invalid) {
      this.editCommentForm.markAllAsTouched();
      return;
    }

    const text = this.editCommentForm.getRawValue().text.trim();
    this.comments = this.comments.map(current => current.id === comment.id ? { ...current, text } : current);
    this.cancelEdit();
  }

  deleteComment(comment: DraftComment): void {
    Swal.fire({
      title: "Eliminar comentario",
      text: "Esta acción no se puede deshacer.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonText: "Sí, eliminar",
      cancelButtonText: "Cancelar",
      confirmButtonColor: "#dc3545"
    }).then(result => {
      if (!result.isConfirmed) {
        return;
      }

      this.comments = this.comments.filter(current => current.id !== comment.id);
      if (this.editingCommentId === comment.id) {
        this.cancelEdit();
      }
    });
  }

  close(): void {
    this.active = false;
  }

  private notifySuccessAndClose(): void {
    this.saving = false;
    this.active = false;
    this.modalSave.emit();
  }

  private resetState(): void {
    this.active = false;
    this.saving = false;
    this.comments = [];
    this.editingCommentId = null;
    this.ticketForm.reset({
      title: "",
      description: "",
      priority: Priority.Medium,
      status: TicketStatus.Open
    });
    this.commentForm.reset({ text: "" });
    this.editCommentForm.reset({ text: "" });
  }
}
