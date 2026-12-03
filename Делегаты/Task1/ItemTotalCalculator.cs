namespace Practice.Delegates
{
    /// <summary>
    /// Рассчитывает итоговую стоимость одной позиции заказа.
    /// </summary>
    /// <param name="item">Исходная товарная позиция.</param>
    /// <param name="transformedUnitPrice">
    /// Цена за единицу после преобразования.
    /// </param>
    /// <returns>Итоговая стоимость позиции.</returns>
    public delegate decimal ItemTotalCalculator(
        OrderItem item,
        decimal transformedUnitPrice);
}
