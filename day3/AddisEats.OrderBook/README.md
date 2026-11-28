# AddisEats.OrderBook

A C# console application that manages an Addis Eats menu, validates and places customer orders, and generates LINQ-powered sales and pagination reports.

## Structure
- `Models/MenuItem.cs` — Immutable record holding item details and enforcing positive ETB pricing.
- `Models/OrderLine.cs` — Immutable record pairing a `MenuItem` with a positive quantity and computed line total.
- `Models/Order.cs` — Domain entity aggregating order lines and calculating the total order amount in ETB.
- `Models/OrderBook.cs` — LINQ-based reporting engine supporting area filtering, total revenue calculation, busiest category detection, and deterministic 5-item pagination.

## How to Run
```bash
dotnet run
```
