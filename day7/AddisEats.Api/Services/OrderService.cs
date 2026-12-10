// In OrderService.cs
public (OrderDto? Order, bool Conflict) UpdateStatus(int id, OrderStatus status)
{
    lock (_lock)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return (null, false);
        }

        if (order.Status == OrderStatus.Delivered && status == OrderStatus.Cancelled)
        {
            return (null, true);
        }

        order.Status = status;
        return (order.ToDto(), false);
    }
}

public bool Delete(int id)
{
    lock (_lock)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return false;
        }

        _orders.Remove(order);
        return true;
    }
}