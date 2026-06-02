namespace SmartBridge;

public class HighValueDiscountRule : IDiscountRule
{
    public void Apply(Order order)
    {
        if (order.TotalAmount > 1000)
        {
            order.TotalAmount *= 0.9m; // 10% discount
        }
    }
}

public class WelcomeDiscountRule : IDiscountRule
{
    public void Apply(Order order)
    {
        // Simple rule: always apply a small discount for demonstration if it's a new order
        if (order.Status == OrderStatus.New)
        {
            order.TotalAmount -= 5;
        }
    }
}
