using System.Reflection;

namespace SmartBridge
{
    class Program
    {
        static async Task Main(string[] args)
        {
            OrderProcessor processor = new OrderProcessor();
            AuditLogger logger = new AuditLogger();

            // Подписываем логгер на событие изменения состояния заказа
            processor.OnOrderStateChanged += logger.LogEvent;

            List<Order> batch = new List<Order>();

            // Добавляем 10 заказов для проверки параллельной обработки
            for (int i = 1; i <= 10; i++)
            {
                batch.Add(new Order 
                { 
                    UserEmail = $"user{i}@example.com", 
                    TotalAmount = 100 * i 
                });
            }

            // Добавляем некорректный заказ для проверки валидации
            batch.Add(new Order
            {
                UserEmail = "", // Ошибка: поле пустое
                TotalAmount = 500
            });

            Console.WriteLine("--- Начинаем пакетную обработку ---");
            await processor.ProcessBatch(batch);
            Console.WriteLine("--- Пакетная обработка завершена ---");

            Console.WriteLine("\nСтатистика:");
            foreach (var order in batch)
            {
                Console.WriteLine($"Заказ {order.Id.ToString().Substring(0, 8)}: Статус = {order.Status}, Итоговая сумма = {order.TotalAmount:C}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}