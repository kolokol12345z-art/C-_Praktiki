using System;

namespace StoreAnalytics.Models
{
    /// <summary>
    /// Товар магазина.
    /// </summary>
    /// <param name="Id">Идентификатор товара.</param>
    /// <param name="Name">Название товара.</param>
    /// <param name="CategoryId">Идентификатор категории.</param>
    /// <param name="SupplierId">Идентификатор поставщика (может отсутствовать).</param>
    /// <param name="Price">Цена за единицу.</param>
    /// <param name="StockQuantity">Остаток на складе.</param>
    /// <param name="IsActive">Признак активного товара.</param>
    /// <param name="CreatedAt">Дата создания товара.</param>
    public sealed record Product(
        int Id,
        string Name,
        int CategoryId,
        int? SupplierId,
        decimal Price,
        int StockQuantity,
        bool IsActive,
        DateTime CreatedAt);
}
