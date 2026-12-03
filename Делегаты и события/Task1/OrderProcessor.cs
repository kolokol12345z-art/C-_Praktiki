using System;
using System.Collections.Generic;

namespace Practice.Delegates
{
    /// <summary>
    /// Обрабатывает заказы интернет-магазина.
    /// </summary>
    public sealed class OrderProcessor
    {
        /// <summary>
        /// Название параметра с позициями заказа для сообщений об ошибках.
        /// </summary>
        private const string ItemsParameterName = "items";

        /// <summary>
        /// Возникает после успешной обработки заказа.
        /// </summary>
        public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;

        /// <summary>
        /// Обрабатывает заказ и возвращает его итоговую стоимость.
        /// </summary>
        /// <param name="orderId">Номер заказа (положительное число).</param>
        /// <param name="items">Товарные позиции заказа.</param>
        /// <param name="shouldProcess">
        /// Определяет, включать ли позицию в расчет.
        /// </param>
        /// <param name="transformPrice">
        /// Преобразует цену за единицу (скидка, налог, округление).
        /// </param>
        /// <param name="calculateItemTotal">
        /// Рассчитывает итоговую стоимость позиции.
        /// </param>
        /// <param name="log">Необязательный обработчик для журнала.</param>
        /// <returns>Итоговая стоимость заказа.</returns>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если items, shouldProcess, transformPrice
        /// или calculateItemTotal равны null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если номер заказа не положительный,
        /// цена отрицательная или количество не положительное.
        /// </exception>
        /// <exception cref="AggregateException">
        /// Возникает, если один или несколько подписчиков события
        /// выбросили исключение. Остальные подписчики при этом
        /// успевают получить событие.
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

                log?.Invoke(
                    $"Цена \"{item.Name}\": {item.Price:F2} -> {transformedPrice:F2}.");

                var itemTotal = calculateItemTotal(item, transformedPrice);

                log?.Invoke($"Стоимость позиции \"{item.Name}\": {itemTotal:F2}.");

                total += itemTotal;
                processedItemsCount++;
            }

            log?.Invoke($"Обработка заказа {orderId} завершена. Итого: {total:F2}.");

            var eventArgs = new OrderProcessedEventArgs(
                orderId,
                total,
                processedItemsCount,
                DateTimeOffset.Now);

            OnOrderProcessed(eventArgs);

            return total;
        }

        /// <summary>
        /// Вызывает событие OrderProcessed. Если подписчик выбросил
        /// исключение, остальные подписчики все равно будут вызваны,
        /// а ошибки собраны в AggregateException.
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

            foreach (var handler in handlers.GetInvocationList())
            {
                try
                {
                    ((EventHandler<OrderProcessedEventArgs>)handler)(this, e);
                }
                catch (Exception ex) when (ex is not OutOfMemoryException)
                {
                    // Ошибка одного подписчика не прерывает остальных.
                    errors ??= new List<Exception>();
                    errors.Add(ex);
                }
            }

            if (errors != null)
            {
                throw new AggregateException(
                    "Ошибки в обработчиках события OrderProcessed.",
                    errors);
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
                throw new ArgumentException(
                    "Заказ содержит пустую позицию.",
                    ItemsParameterName);
            }

            if (item.Price < 0)
            {
                throw new ArgumentOutOfRangeException(
                    ItemsParameterName,
                    $"Цена товара \"{item.Name}\" не может быть отрицательной.");
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    ItemsParameterName,
                    $"Количество товара \"{item.Name}\" должно быть положительным.");
            }
        }
    }
}
