namespace SmartBridge;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string UserEmail { get; set; }
    [Required]
    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.New;

}