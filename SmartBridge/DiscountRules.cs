namespace SmartBridge;

public class HighValueDiscountRule : IDiscountRule
{
    public void Apply(Order order)
    {
        var amountProperty = order.GetType().GetProperty("TotalAmount");
        var amount = (decimal)amountProperty.GetValue(order);

        if (amount > 1000)
        {
            amountProperty.SetValue(order, amount * 0.9m);
        }
    }
}

public class WelcomeDiscountRule : IDiscountRule
{
    public void Apply(Order order)
    {
        var statusProperty = order.GetType().GetProperty("Status");
        var status = statusProperty.GetValue(order);

        if (status.Equals(OrderStatus.New))
        {
            var amountProperty = order.GetType().GetProperty("TotalAmount");
            var amount = (decimal)amountProperty.GetValue(order);
            amountProperty.SetValue(order, amount - 5);
        }
    }
}