using System;
using System.Collections.Generic;
using StoreAnalytics.Models;

namespace StoreAnalytics.Data
{
    /// <summary>
    /// Создает тестовые данные с фиксированными датами.
    /// </summary>
    public static class TestDataFactory
    {
        /// <summary>
        /// Создает категории. Категория "Игрушки" не содержит товаров.
        /// </summary>
        /// <returns>Список категорий.</returns>
        public static List<Category> CreateCategories()
        {
            return new List<Category>
            {
                new(1, "Электроника"),
                new(2, "Бытовая техника"),
                new(3, "Книги"),
                new(4, "Одежда"),
                new(5, "Игрушки")
            };
        }

        /// <summary>
        /// Создает поставщиков. У поставщика с Id 6 нет товаров.
        /// </summary>
        /// <returns>Список поставщиков.</returns>
        public static List<Supplier> CreateSuppliers()
        {
            return new List<Supplier>
            {
                new(1, "ТехноМир", 4.8m),
                new(2, "ДигиталПлюс", 4.5m),
                new(3, "ДомКомфорт", 4.2m),
                new(4, "ГлобалТрейд", 3.9m),
                new(5, "КнигоМир", 4.7m),
                new(6, "Резервный поставщик", 3.0m)
            };
        }

        /// <summary>
        /// Создает товары. Среди них есть товар без поставщика (Id 7),
        /// неактивный товар (Id 8), товар с нулевым остатком (Id 4),
        /// товары с одинаковой ценой и товар, который никто не покупал (Id 18).
        /// </summary>
        /// <returns>Список товаров.</returns>
        public static List<Product> CreateProducts()
        {
            return new List<Product>
            {
                new(1, "Ноутбук Pro 15", 1, 1, 85000m, 12, true, new DateTime(2025, 9, 1)),
                new(2, "Смартфон X", 1, 1, 55000m, 30, true, new DateTime(2025, 9, 3)),
                new(3, "Наушники Air", 1, 2, 7500m, 50, true, new DateTime(2025, 9, 5)),
                new(4, "Умные часы", 1, 2, 12000m, 0, true, new DateTime(2025, 9, 7)),
                new(5, "Игровой монитор", 1, 1, 32000m, 8, true, new DateTime(2025, 9, 9)),
                new(6, "Планшет Lite", 1, 2, 18000m, 4, true, new DateTime(2025, 9, 11)),
                new(7, "Док-станция", 1, null, 7500m, 15, true, new DateTime(2025, 9, 13)),
                new(8, "Старый телефон", 1, 2, 3000m, 5, false, new DateTime(2024, 5, 20)),
                new(9, "Пылесос Turbo", 2, 3, 15000m, 20, true, new DateTime(2025, 10, 1)),
                new(10, "Робот-пылесос", 2, 3, 45000m, 6, true, new DateTime(2025, 10, 3)),
                new(11, "Кофемашина", 2, 4, 38000m, 10, true, new DateTime(2025, 10, 5)),
                new(12, "Чайник", 2, 4, 2500m, 100, true, new DateTime(2025, 10, 7)),
                new(13, "Тостер", 2, 4, 2500m, 40, true, new DateTime(2025, 10, 9)),
                new(14, "Микроволновка", 2, 3, 9000m, 3, true, new DateTime(2025, 10, 11)),
                new(15, "Книга C# для начинающих", 3, 5, 1200m, 200, true, new DateTime(2025, 11, 1)),
                new(16, "Книга LINQ на практике", 3, 5, 1200m, 150, true, new DateTime(2025, 11, 3)),
                new(17, "Книга Алгоритмы", 3, 5, 2500m, 60, true, new DateTime(2025, 11, 5)),
                new(18, "Коллекционное издание", 3, 5, 6000m, 2, true, new DateTime(2025, 11, 7)),
                new(19, "Футболка", 4, 4, 1500m, 80, true, new DateTime(2025, 12, 1)),
                new(20, "Джинсы", 4, 4, 4500m, 35, true, new DateTime(2025, 12, 3)),
                new(21, "Куртка", 4, 4, 12000m, 7, true, new DateTime(2025, 12, 5)),
                new(22, "Кроссовки", 4, 2, 8500m, 25, true, new DateTime(2025, 12, 7)),
                new(23, "Рабочая станция", 1, 1, 150000m, 2, true, new DateTime(2025, 12, 9))
            };
        }

        /// <summary>
        /// Создает заказы. Товар с Id 3 встречается в нескольких заказах.
        /// </summary>
        /// <returns>Список заказов.</returns>
        public static List<Order> CreateOrders()
        {
            return new List<Order>
            {
                new(1, 101, new DateTime(2026, 1, 10), new List<OrderItem>
                {
                    new(1, 1, 85000m),
                    new(3, 2, 7500m),
                    new(15, 1, 1200m)
                }),
                new(2, 102, new DateTime(2026, 1, 12), new List<OrderItem>
                {
                    new(2, 1, 55000m),
                    new(3, 1, 7500m)
                }),
                new(3, 101, new DateTime(2026, 1, 15), new List<OrderItem>
                {
                    new(9, 1, 15000m),
                    new(12, 2, 2500m),
                    new(16, 1, 1200m)
                }),
                new(4, 103, new DateTime(2026, 1, 20), new List<OrderItem>
                {
                    new(10, 1, 45000m),
                    new(3, 3, 7500m)
                }),
                new(5, 104, new DateTime(2026, 2, 2), new List<OrderItem>
                {
                    new(5, 1, 32000m),
                    new(20, 2, 4500m),
                    new(19, 3, 1500m)
                }),
                new(6, 102, new DateTime(2026, 2, 5), new List<OrderItem>
                {
                    new(11, 1, 38000m),
                    new(13, 2, 2500m),
                    new(17, 1, 2500m)
                }),
                new(7, 105, new DateTime(2026, 2, 14), new List<OrderItem>
                {
                    new(2, 2, 55000m),
                    new(21, 1, 12000m)
                }),
                new(8, 103, new DateTime(2026, 2, 20), new List<OrderItem>
                {
                    new(14, 1, 9000m),
                    new(22, 1, 8500m),
                    new(15, 2, 1200m)
                }),
                new(9, 106, new DateTime(2026, 3, 1), new List<OrderItem>
                {
                    new(1, 1, 85000m),
                    new(6, 1, 18000m),
                    new(12, 1, 2500m)
                })
            };
        }
    }
}
