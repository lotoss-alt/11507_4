using System.Reflection;

namespace SmartBridge
{
    class Program
    {
        static async Task Main(string[] args)
        {
            OrderProcessor processor = new OrderProcessor();
            AuditLogger logger = new AuditLogger();

            processor.OnOrderStateChanged += logger.LogEvent;

            List<Order> batch = new List<Order>();

            for (int i = 1; i <= 10; i++)
            {
                batch.Add(new Order 
                { 
                    UserEmail = $"user{i}@example.com", 
                    TotalAmount = 100 * i 
                });
            }

            batch.Add(new Order
            {
                UserEmail = "", 
                TotalAmount = 500
            });

            Console.WriteLine("--- Начинаем пакетную обработку ---");
            await processor.ProcessBatch(batch);
            Console.WriteLine("--- Пакетная обработка завершена ---");

            Console.WriteLine("\nСтатистика:");
            foreach (var order in batch)
            {
                var id = order.GetType().GetProperty("Id").GetValue(order).ToString();
                var status = order.GetType().GetProperty("Status").GetValue(order);
                var amount = order.GetType().GetProperty("TotalAmount").GetValue(order);
                Console.WriteLine($"Заказ {id.Substring(0, 8)}: Статус = {status}, Итоговая сумма = {amount:C}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}