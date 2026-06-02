namespace SmartBridge;

public interface IDiscountRule
{
    void Apply(Order order);
}
