using System;
using System.Collections.Generic;

namespace StoreAnalytics.Models
{
    /// <summary>
    /// Заказ покупателя.
    /// </summary>
    /// <param name="Id">Идентификатор заказа.</param>
    /// <param name="CustomerId">Идентификатор покупателя.</param>
    /// <param name="CreatedAt">Дата создания заказа.</param>
    /// <param name="Items">Строки заказа.</param>
    public sealed record Order(
        int Id,
        int CustomerId,
        DateTime CreatedAt,
        IReadOnlyList<OrderItem> Items);
}
