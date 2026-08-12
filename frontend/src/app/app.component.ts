import { Component } from "@angular/core";
import { RouterOutlet } from "@angular/router";
import { UiAlertComponent } from "./shared/components/ui-alert/ui-alert.component";

@Component({
  selector: "app-root",
  standalone: true,
  imports: [RouterOutlet, UiAlertComponent],
  template: `
    <main class="container">
      <h1>Support Tickets</h1>
      <app-ui-alert />
      <router-outlet />
    </main>
  `,
  styles: [`
    .container { max-width: 1100px; margin: 24px auto; padding: 0 16px; }
  `]
})
export class AppComponent { }
