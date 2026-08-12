import { CommonModule } from "@angular/common";
import { Component, ViewChild, inject } from "@angular/core";
import { FormBuilder, ReactiveFormsModule } from "@angular/forms";
import { finalize } from "rxjs";
import { Priority, TicketQuery, TicketResponse, TicketStatus } from "../models/ticket.models";
import { TicketsService } from "../services/tickets.service";
import { TicketCreateOrEditPage } from "../components/ticket-create-or-edit.page";
import { TicketViewDetailModalComponent } from "../components/ticket-view-detail-modal.component";

@Component({
  selector: "app-tickets-list-page",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TicketCreateOrEditPage, TicketViewDetailModalComponent],
  templateUrl: "./tickets-list.page.html",
  styleUrl: "./tickets-list.page.css"
})
export class TicketsListPage {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(TicketsService);

  loading = false;
  data: TicketResponse[] = [];
  total = 0;
  page = 1;
  pageSize = 10;

  readonly filters = this.fb.group({
    q: [""],
    status: [""],
    priority: [""]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;

    const raw = this.filters.getRawValue();
    const query: TicketQuery = {
      page: this.page,
      pageSize: this.pageSize,
      q: raw.q || undefined,
      status: raw.status === "" ? undefined : Number(raw.status) as TicketStatus,
      priority: raw.priority === "" ? undefined : Number(raw.priority) as Priority
    };

    this.service.getTickets(query)
      .pipe(finalize(() => this.loading = false))
      .subscribe(res => {
        this.data = res.items;
        this.total = res.total;
      });
  }

  next(): void {
    this.page++;
    this.load();
  }

  prev(): void {
    if (this.page > 1) {
      this.page--;
      this.load();
    }
  }

  priorityText(value: Priority): string {
    return Priority[value];
  }

  statusText(value: TicketStatus): string {
    return TicketStatus[value];
  }

  createTicket(): void {
    this.createOrEditTicketModal.show();
  }

  showDetail(ticketId: string): void {
    this.ticketDetailModal.show(ticketId);
  }

  reloadPage(): void {
    this.page = 1;
    this.load();
  }

  @ViewChild('createOrEditTicketModal', { static: true })
  createOrEditTicketModal!: TicketCreateOrEditPage;

  @ViewChild('ticketDetailModal', { static: true })
  ticketDetailModal!: TicketViewDetailModalComponent;
}
