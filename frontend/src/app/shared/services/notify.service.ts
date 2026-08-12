import { Injectable, signal } from "@angular/core";

export type NotifyType = "success" | "error" | "info";

export interface NotifyMessage {
  type: NotifyType;
  text: string;
}

@Injectable({ providedIn: "root" })
export class NotifyService {
  readonly message = signal<NotifyMessage | null>(null);

  show(type: NotifyType, text: string): void {
    this.message.set({ type, text });
    setTimeout(() => this.clear(), 4000);
  }

  clear(): void {
    this.message.set(null);
  }
}
