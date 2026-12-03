using System;
using System.Collections.Generic;

namespace Practice.Delegates
{
    /// <summary>
    /// Точка входа программы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Демонстрирует работу OrderProcessor: делегаты, лямбды,
        /// замыкания и события.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            var processor = new OrderProcessor();
            var processedOrders = 0;

            // Подписка методом и лямбдой (замыкание на processedOrders).
            processor.OrderProcessed += PrintOrderProcessed;
            processor.OrderProcessed += (sender, e) => processedOrders++;

            // Мультикаст-делегат: журнал выводится на экран и сохраняется.
            var history = new List<string>();
            Action<string> log = Console.WriteLine;
            log += message => history.Add(message);

            var items = new List<OrderItem>
            {
                new("Ноутбук", 50000m, 1),
                new("Мышь", 1500m, 2),
                new("Подарочная карта", 1000m, 1)
            };

            // Замыкания: лямбды используют внешние переменные.
            var excludedName = "Подарочная карта";
            var discount = 0.1m;

            Predicate<OrderItem> shouldProcess =
                item => item.Name != excludedName;

            Func<decimal, decimal> transformPrice =
                price => Math.Round(price * (1 - discount), 2);

            // Static-лямбда: не захватывает внешние переменные.
            ItemTotalCalculator calculateItemTotal =
                static (item, price) => price * item.Quantity;

            Console.WriteLine("=== Заказ 1 ===");

            var total = processor.Process(
                1,
                items,
                shouldProcess,
                transformPrice,
                calculateItemTotal,
                log);

            Console.WriteLine($"Возвращено: {total:F2}");

            // Подписчик, который выбрасывает исключение.
            EventHandler<OrderProcessedEventArgs> failingHandler =
                (sender, e) => throw new InvalidOperationException("Ошибка в подписчике.");

            processor.OrderProcessed += failingHandler;

            Console.WriteLine();
            Console.WriteLine("=== Заказ 2 (есть ошибочный подписчик) ===");

            try
            {
                processor.Process(
                    2,
                    items,
                    shouldProcess,
                    transformPrice,
                    calculateItemTotal);
            }
            catch (AggregateException ex)
            {
                foreach (var inner in ex.InnerExceptions)
                {
                    Console.WriteLine($"Ошибка подписчика: {inner.Message}");
                }
            }

            // Отписка обработчика.
            processor.OrderProcessed -= failingHandler;

            Console.WriteLine();
            Console.WriteLine("=== Заказ 3 (ошибочный подписчик отписан) ===");

            processor.Process(
                3,
                items,
                shouldProcess,
                transformPrice,
                calculateItemTotal);

            Console.WriteLine();
            Console.WriteLine($"Обработано заказов: {processedOrders}");
            Console.WriteLine($"Записей в журнале: {history.Count}");

            Console.WriteLine();
            Console.WriteLine("=== Некорректный номер заказа ===");

            try
            {
                processor.Process(
                    0,
                    items,
                    shouldProcess,
                    transformPrice,
                    calculateItemTotal);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.ParamName}");
            }

            Console.ReadLine();
        }

        /// <summary>
        /// Выводит на экран информацию об обработанном заказе.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private static void PrintOrderProcessed(
            object? sender,
            OrderProcessedEventArgs e)
        {
            Console.WriteLine(
                $"Событие: заказ {e.OrderId} обработан, "
                + $"позиций: {e.ProcessedItemsCount}, "
                + $"итого: {e.Total:F2}, время: {e.ProcessedAt:HH:mm:ss}.");
        }
    }
}
