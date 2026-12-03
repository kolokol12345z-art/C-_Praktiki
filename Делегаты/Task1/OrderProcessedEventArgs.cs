using System;

namespace Practice.Delegates
{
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
        /// <param name="processedItemsCount">
        /// Количество обработанных позиций.
        /// </param>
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
}
