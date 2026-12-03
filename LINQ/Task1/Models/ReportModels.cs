using System.Collections.Generic;

namespace StoreAnalytics.Models
{
    /// <summary>
    /// Товар в выдаче каталога.
    /// </summary>
    /// <param name="Id">Идентификатор товара.</param>
    /// <param name="Name">Название товара.</param>
    /// <param name="CategoryName">Название категории.</param>
    /// <param name="SupplierName">Название поставщика.</param>
    /// <param name="Price">Цена без НДС.</param>
    /// <param name="PriceWithTax">Цена с НДС 20%.</param>
    /// <param name="StockStatus">Текстовый статус остатка.</param>
    /// <param name="IsActive">Признак активного товара.</param>
    public sealed record ProductCatalogItem(
        int Id,
        string Name,
        string CategoryName,
        string SupplierName,
        decimal Price,
        decimal PriceWithTax,
        string StockStatus,
        bool IsActive);

    /// <summary>
    /// Итоговый отчет по магазину.
    /// </summary>
    /// <param name="TotalProducts">Число всех товаров.</param>
    /// <param name="ActiveProducts">Число активных товаров.</param>
    /// <param name="OutOfStockProducts">Число товаров с нулевым остатком.</param>
    /// <param name="TotalStockValue">Суммарная стоимость запасов.</param>
    /// <param name="AverageActiveProductPrice">
    /// Средняя цена активных товаров или null, если их нет.
    /// </param>
    /// <param name="CatalogPage">Страница каталога.</param>
    /// <param name="Categories">Отчет по категориям.</param>
    /// <param name="TopSellingProducts">Рейтинг самых продаваемых товаров.</param>
    public sealed record StoreAnalyticsReport(
        int TotalProducts,
        int ActiveProducts,
        int OutOfStockProducts,
        decimal TotalStockValue,
        decimal? AverageActiveProductPrice,
        IReadOnlyList<ProductCatalogItem> CatalogPage,
        IReadOnlyList<CategoryStockReport> Categories,
        IReadOnlyList<ProductSalesReport> TopSellingProducts);

    /// <summary>
    /// Отчет по остаткам в категории.
    /// </summary>
    /// <param name="CategoryName">Название категории.</param>
    /// <param name="ProductCount">Число товаров.</param>
    /// <param name="ActiveProductCount">Число активных товаров.</param>
    /// <param name="InStockProductCount">Число товаров с остатком больше нуля.</param>
    /// <param name="TotalStockQuantity">Суммарный остаток.</param>
    /// <param name="TotalStockValue">Суммарная стоимость запасов.</param>
    /// <param name="AveragePrice">Средняя цена или null для пустой категории.</param>
    /// <param name="MinPrice">Минимальная цена или null для пустой категории.</param>
    /// <param name="MaxPrice">Максимальная цена или null для пустой категории.</param>
    public sealed record CategoryStockReport(
        string CategoryName,
        int ProductCount,
        int ActiveProductCount,
        int InStockProductCount,
        int TotalStockQuantity,
        decimal TotalStockValue,
        decimal? AveragePrice,
        decimal? MinPrice,
        decimal? MaxPrice);

    /// <summary>
    /// Отчет по продажам товара.
    /// </summary>
    /// <param name="ProductId">Идентификатор товара.</param>
    /// <param name="ProductName">Название товара.</param>
    /// <param name="TotalQuantity">Общее число проданных единиц.</param>
    /// <param name="OrdersCount">Число уникальных заказов с товаром.</param>
    /// <param name="Revenue">Выручка.</param>
    public sealed record ProductSalesReport(
        int ProductId,
        string ProductName,
        int TotalQuantity,
        int OrdersCount,
        decimal Revenue);

    /// <summary>
    /// Число товаров категории в ценовом диапазоне.
    /// </summary>
    /// <param name="CategoryName">Название категории.</param>
    /// <param name="PriceRangeStart">Нижняя граница диапазона.</param>
    /// <param name="PriceRangeEnd">Верхняя граница диапазона.</param>
    /// <param name="ProductCount">Число товаров в диапазоне.</param>
    public sealed record CategoryPriceRangeReport(
        string CategoryName,
        decimal PriceRangeStart,
        decimal PriceRangeEnd,
        int ProductCount);
}
