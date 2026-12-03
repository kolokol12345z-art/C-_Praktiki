namespace StoreAnalytics.Models
{
    /// <summary>
    /// Поставщик товаров.
    /// </summary>
    /// <param name="Id">Идентификатор поставщика.</param>
    /// <param name="Name">Название поставщика.</param>
    /// <param name="Rating">Рейтинг поставщика.</param>
    public sealed record Supplier(
        int Id,
        string Name,
        decimal Rating);
}
