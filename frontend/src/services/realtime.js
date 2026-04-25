import * as signalR from "@microsoft/signalr";

export function createDispatchConnection() {
  return new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5000/hubs/dispatch")
    .withAutomaticReconnect()
    .build();
}
