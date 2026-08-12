import { Routes } from "@angular/router";
import { TicketsListPage } from "./features/tickets/pages/tickets-list.page";

export const routes: Routes = [
  { path: "", redirectTo: "tickets", pathMatch: "full" },
  { path: "tickets", component: TicketsListPage }
];
