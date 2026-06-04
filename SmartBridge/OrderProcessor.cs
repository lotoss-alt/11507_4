using System.Reflection;

namespace SmartBridge;

public class OrderProcessor
{
    public event Action<Guid, string> OnOrderStateChanged;
    private static readonly Random _random = new Random();
    private readonly SemaphoreSlim _deliverySemaphore = new SemaphoreSlim(5);

    public bool ValidateOrder(Order order)
    {
        var type = order.GetType();
        var properties = type.GetProperties();

        foreach (var prop in properties)
        {
            if (prop.IsDefined(typeof(RequiredAttribute), true))
            {
                var value = prop.GetValue(order);
                if (value == null || (value is string s && string.IsNullOrWhiteSpace(s)) || (value is decimal d && d <= 0))
                {
                    OnOrderStateChanged?.Invoke(order.Id, $"Ошибка валидации: поле {prop.Name} обязательно.");
                    return false;
                }
            }
        }

        OnOrderStateChanged?.Invoke(order.Id, "Валидация пройдена.");
        return true;
    }

    public void ApplyDiscounts(Order order)
    {
        var discountType = typeof(IDiscountRule);
        var ruleTypes = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => discountType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        foreach (var type in ruleTypes)
        {
            var rule = (IDiscountRule)Activator.CreateInstance(type);
            rule.Apply(order);
        }

        OnOrderStateChanged?.Invoke(order.Id, "Скидки применены.");
    }

    public async Task SendToDeliveryAsync(Order order)
    {
        var statusProperty = order.GetType().GetProperty("Status");
        var statusValue = statusProperty.GetValue(order);

        if (!statusValue.Equals(OrderStatus.Paid))
        {
            OnOrderStateChanged?.Invoke(order.Id, "Ошибка: заказ не оплачен.");
            throw new InvalidOperationException("Заказ должен быть оплачен перед отправкой в доставку.");
        }

        await _deliverySemaphore.WaitAsync();
        try
        {
            await Task.Delay(500);

            if (_random.Next(1, 101) == 1)
            {
                statusProperty.SetValue(order, OrderStatus.Failed);
                OnOrderStateChanged?.Invoke(order.Id, "Внешнее приложение ответило ошибкой.");
            }
            else
            {
                statusProperty.SetValue(order, OrderStatus.Delivered);
                OnOrderStateChanged?.Invoke(order.Id, "Доставка подтверждена.");
            }
        }
        finally
        {
            _deliverySemaphore.Release();
        }
    }

    public async Task ProcessOrderAsync(Order order)
    {
        if (!ValidateOrder(order))
        {
            order.GetType().GetProperty("Status").SetValue(order, OrderStatus.Failed);
            return;
        }

        ApplyDiscounts(order);

        order.GetType().GetProperty("Status").SetValue(order, OrderStatus.Paid);
        OnOrderStateChanged?.Invoke(order.Id, "Заказ оплачен.");

        try
        {
            await SendToDeliveryAsync(order);
        }
        catch (Exception ex)
        {
            order.GetType().GetProperty("Status").SetValue(order, OrderStatus.Failed);
            OnOrderStateChanged?.Invoke(order.Id, $"Критическая ошибка: {ex.Message}");
        }
    }

    public async Task ProcessBatch(List<Order> orders)
    {
        var tasks = orders.Select(o => ProcessOrderAsync(o));
        await Task.WhenAll(tasks);
        Console.WriteLine("Обработка всей пачки завершена.");
    }
}