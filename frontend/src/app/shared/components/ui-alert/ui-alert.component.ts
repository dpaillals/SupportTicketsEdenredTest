import { CommonModule } from "@angular/common";
import { Component, computed, inject } from "@angular/core";
import { NotifyService } from "../../services/notify.service";

@Component({
  selector: "app-ui-alert",
  standalone: true,
  imports: [CommonModule],
  template: `
    <div *ngIf="msg()" class="alert" [class.ok]="msg()?.type === 'success'" [class.err]="msg()?.type === 'error'">
      {{ msg()?.text }}
    </div>
  `,
  styles: [`
    .alert { padding: 10px 14px; border-radius: 10px; margin-bottom: 12px; font-weight: 600; }
    .ok { background: #dcfce7; color: #166534; }
    .err { background: #fee2e2; color: #991b1b; }
  `]
})
export class UiAlertComponent {
  private readonly notify = inject(NotifyService);
  readonly msg = computed(() => this.notify.message());
}
