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
}
