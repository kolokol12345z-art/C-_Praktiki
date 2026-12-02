using System;
using System.Collections.Generic;

namespace Practice.Delegates
{
    /// <summary>
    /// Товарная позиция заказа.
    /// </summary>
    public sealed class OrderItem
    {
        /// <summary>
        /// Создает товарную позицию.
        /// </summary>
        /// <param name="name">Название товара.</param>
        /// <param name="price">Цена за единицу.</param>
        /// <param name="quantity">Количество.</param>
        public OrderItem(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        /// <summary>
        /// Название товара.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Цена за единицу.
        /// </summary>
        public decimal Price { get; }

        /// <summary>
        /// Количество.
        /// </summary>
        public int Quantity { get; }
    }

    /// <summary>
    /// Данные события завершения обработки заказа.
    /// </summary>
    public sealed class OrderProcessedEventArgs : EventArgs
    {
        /// <summary>
        /// Создает данные события.
        /// </summary>
        /// <param name="orderId">Номер заказа.</param>
        /// <param name="total">Итоговая стоимость.</param>
        /// <param name="processedItemsCount">Количество обработанных позиций.</param>
        /// <param name="processedAt">Время завершения обработки.</param>
        public OrderProcessedEventArgs(
            int orderId,
            decimal total,
            int processedItemsCount,
            DateTimeOffset processedAt)
        {
            OrderId = orderId;
            Total = total;
            ProcessedItemsCount = processedItemsCount;
            ProcessedAt = processedAt;
        }

        /// <summary>
        /// Номер заказа.
        /// </summary>
        public int OrderId { get; }

        /// <summary>
        /// Итоговая стоимость заказа.
        /// </summary>
        public decimal Total { get; }

        /// <summary>
        /// Количество обработанных позиций.
        /// </summary>
        public int ProcessedItemsCount { get; }

        /// <summary>
        /// Время завершения обработки.
        /// </summary>
        public DateTimeOffset ProcessedAt { get; }
    }

    /// <summary>
    /// Рассчитывает итоговую стоимость одной позиции заказа.
    /// </summary>
    /// <param name="item">Исходная товарная позиция.</param>
    /// <param name="transformedUnitPrice">Цена за единицу после преобразования.</param>
    /// <returns>Итоговая стоимость позиции.</returns>
    public delegate decimal ItemTotalCalculator(
        OrderItem item,
        decimal transformedUnitPrice);

    /// <summary>
    /// Обрабатывает заказы интернет-магазина.
    /// </summary>
    public sealed class OrderProcessor
    {
        /// <summary>
        /// Возникает после успешной обработки заказа.
        /// </summary>
        public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;

        /// <summary>
        /// Обрабатывает заказ и возвращает его итоговую стоимость.
        /// </summary>
        /// <param name="orderId">Номер заказа (положительное число).</param>
        /// <param name="items">Товарные позиции заказа.</param>
        /// <param name="shouldProcess">Определяет, включать ли позицию в расчет.</param>
        /// <param name="transformPrice">Преобразует цену за единицу (скидка, налог, округление).</param>
        /// <param name="calculateItemTotal">Рассчитывает итоговую стоимость позиции.</param>
        /// <param name="log">Необязательный обработчик для записи журнала.</param>
        /// <returns>Итоговая стоимость заказа.</returns>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если items, shouldProcess, transformPrice или calculateItemTotal равны null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если номер заказа не положительный, цена отрицательная или количество не положительное.
        /// </exception>
        /// <exception cref="AggregateException">
        /// Возникает, если один или несколько подписчиков события выбросили исключение.
        /// Все остальные подписчики при этом успевают получить событие.
        /// </exception>
        public decimal Process(
            int orderId,
            IEnumerable<OrderItem> items,
            Predicate<OrderItem> shouldProcess,
            Func<decimal, decimal> transformPrice,
            ItemTotalCalculator calculateItemTotal,
            Action<string>? log = null)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            if (shouldProcess == null)
            {
                throw new ArgumentNullException(nameof(shouldProcess));
            }

            if (transformPrice == null)
            {
                throw new ArgumentNullException(nameof(transformPrice));
            }

            if (calculateItemTotal == null)
            {
                throw new ArgumentNullException(nameof(calculateItemTotal));
            }

            if (orderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(orderId));
            }

            var orderItems = new List<OrderItem>(items);

            foreach (var item in orderItems)
            {
                ValidateItem(item);
            }

            log?.Invoke($"Начата обработка заказа {orderId}.");

            var total = 0m;
            var processedItemsCount = 0;

            foreach (var item in orderItems)
            {
                if (!shouldProcess(item))
                {
                    log?.Invoke($"Товар \"{item.Name}\" исключен из расчета.");
                    continue;
                }

                var transformedPrice = transformPrice(item.Price);
                log?.Invoke($"Цена товара \"{item.Name}\" преобразована: {item.Price:F2} -> {transformedPrice:F2}.");

                var itemTotal = calculateItemTotal(item, transformedPrice);
                log?.Invoke($"Стоимость позиции \"{item.Name}\": {itemTotal:F2}.");

                total += itemTotal;
                processedItemsCount++;
            }

            log?.Invoke($"Обработка заказа {orderId} завершена. Итого: {total:F2}.");

            OnOrderProcessed(new OrderProcessedEventArgs(orderId, total, processedItemsCount, DateTimeOffset.Now));

            return total;
        }

        /// <summary>
        /// Вызывает событие OrderProcessed. Если подписчик выбросил исключение,
        /// остальные подписчики все равно будут вызваны, а ошибки собраны в AggregateException.
        /// </summary>
        /// <param name="e">Данные события.</param>
        private void OnOrderProcessed(OrderProcessedEventArgs e)
        {
            var handlers = OrderProcessed;

            if (handlers == null)
            {
                return;
            }

            List<Exception>? errors = null;

            foreach (EventHandler<OrderProcessedEventArgs> handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, e);
                }
                catch (Exception ex)
                {
                    errors ??= new List<Exception>();
                    errors.Add(ex);
                }
            }

            if (errors != null)
            {
                throw new AggregateException("Ошибки в обработчиках события OrderProcessed.", errors);
            }
        }

        /// <summary>
        /// Проверяет корректность товарной позиции.
        /// </summary>
        /// <param name="item">Проверяемая позиция.</param>
        private static void ValidateItem(OrderItem item)
        {
            if (item == null)
            {
                throw new ArgumentException("Заказ содержит пустую позицию.", "items");
            }

            if (item.Price < 0)
            {
                throw new ArgumentOutOfRangeException("items", $"Цена товара \"{item.Name}\" не может быть отрицательной.");
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentOutOfRangeException("items", $"Количество товара \"{item.Name}\" должно быть положительным.");
            }
        }
    }

    /// <summary>
    /// Точка входа программы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Демонстрирует работу OrderProcessor: делегаты, лямбды, замыкания, события.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            var processor = new OrderProcessor();
            var processedOrders = 0;

            // Подписка методом и лямбдой (замыкание на processedOrders).
            processor.OrderProcessed += PrintOrderProcessed;
            processor.OrderProcessed += (sender, e) => processedOrders++;

            // Мультикаст-делегат: журнал выводится на экран и сохраняется в список.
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

            Predicate<OrderItem> shouldProcess = item => item.Name != excludedName;
            Func<decimal, decimal> transformPrice = price => Math.Round(price * (1 - discount), 2);

            // Static-лямбда: не захватывает внешние переменные.
            ItemTotalCalculator calculateItemTotal = static (item, price) => price * item.Quantity;

            Console.WriteLine("=== Заказ 1 ===");
            var total = processor.Process(1, items, shouldProcess, transformPrice, calculateItemTotal, log);
            Console.WriteLine($"Возвращено: {total:F2}");

            // Подписчик, который выбрасывает исключение.
            EventHandler<OrderProcessedEventArgs> failingHandler =
                (sender, e) => throw new InvalidOperationException("Ошибка в подписчике.");

            processor.OrderProcessed += failingHandler;

            Console.WriteLine();
            Console.WriteLine("=== Заказ 2 (есть ошибочный подписчик) ===");

            try
            {
                processor.Process(2, items, shouldProcess, transformPrice, calculateItemTotal);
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
            processor.Process(3, items, shouldProcess, transformPrice, calculateItemTotal);

            Console.WriteLine();
            Console.WriteLine($"Обработано заказов: {processedOrders}");
            Console.WriteLine($"Записей в журнале: {history.Count}");

            Console.WriteLine();
            Console.WriteLine("=== Некорректный номер заказа ===");

            try
            {
                processor.Process(0, items, shouldProcess, transformPrice, calculateItemTotal);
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
        private static void PrintOrderProcessed(object? sender, OrderProcessedEventArgs e)
        {
            Console.WriteLine(
                $"Событие: заказ {e.OrderId} обработан, позиций: {e.ProcessedItemsCount}, итого: {e.Total:F2}, время: {e.ProcessedAt:HH:mm:ss}.");
        }
    }
}
