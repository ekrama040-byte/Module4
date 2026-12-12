import { useEffect, useState } from "react";
import * as signalR from "@microsoft/signalr";

export interface OrderStatusChangedDto {
  orderId: number;
  status: string;
  changedAtUtc: string;
}

export function useOrderStatus(orderId: number, getAccessToken: () => string) {
  const [status, setStatus] = useState<string | null>(null);

  useEffect(() => {
    const fetchLatestOrder = async () => {
      const res = await fetch(`http://localhost:5150/api/v1/orders/${orderId}`, {
        headers: { Authorization: `Bearer ${getAccessToken()}` },
      });
      if (res.ok) {
        const order = await res.json();
        setStatus(order.status);
      }
    };

    const connection = new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5150/hubs/orders", {
        accessTokenFactory: () => getAccessToken(),
      })
      .withAutomaticReconnect()
      .build();

    connection.on("OrderStatusChanged", (change: OrderStatusChangedDto) => {
      if (change.orderId === orderId) {
        setStatus(change.status);
      }
    });

    connection.onreconnected(async () => {
      await connection.invoke("Watch", orderId);
      await fetchLatestOrder();
    });

    connection
      .start()
      .then(async () => {
        await connection.invoke("Watch", orderId);
        await fetchLatestOrder();
      })
      .catch(console.error);

    return () => {
      connection.stop();
    };
  }, [orderId, getAccessToken]);

  return status;
}