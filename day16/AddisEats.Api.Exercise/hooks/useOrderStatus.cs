import { useEffect, useState } from "react";
import * as signalR from "@microsoft/signalr";

export interface OrderStatusUpdate {
  orderId: number;
  status: string;
  updatedAtUtc: string;
}

export function useOrderStatus(orderId: number, getAccessToken: () => string) {
  const [status, setStatus] = useState<string | null>(null);

  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5150/hubs/orders", {
        accessTokenFactory: () => getAccessToken(),
      })
      .withAutomaticReconnect()
      .build();

    connection.on("OrderStatusUpdated", (update: OrderStatusUpdate) => {
      if (update.orderId === orderId) {
        setStatus(update.status);
      }
    });

    connection
      .start()
      .then(() => connection.invoke("Watch", orderId))
      .catch(console.error);

    return () => {
      connection.stop();
    };
  }, [orderId, getAccessToken]);

  return status;
}