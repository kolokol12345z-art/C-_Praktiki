using System;
using System.Collections.Generic;
using System.Linq;
using StoreAnalytics.Data;
using StoreAnalytics.Models;
using StoreAnalytics.Services;

namespace StoreAnalytics
{
    /// <summary>
    /// Точка входа программы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Формирует отчеты и демонстрирует возможности LINQ.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            var categories = TestDataFactory.CreateCategories();
            var suppliers = TestDataFactory.CreateSuppliers();
            var products = TestDataFactory.CreateProducts();
            var orders = TestDataFactory.CreateOrders();

            var report = StoreAnalyticsService.BuildReport(
                categories,
                suppliers,
                products,
                orders,
                minPrice: null,
                maxPrice: null,
                categoryId: null,
                searchText: null,
                pageNumber: 1,
                pageSize: 5);

            PrintReport(report);

            Console.WriteLine();
            Console.WriteLine("=== Каталог, страница 2 (по 5 товаров) ===");

            var secondPage = StoreAnalyticsService.BuildReport(
                categories,
                suppliers,
                products,
                orders,
                null,
                null,
                null,
                null,
                2,
                5);

            PrintCatalog(secondPage.CatalogPage);

            Console.WriteLine();
            Console.WriteLine("=== Каталог: книги от 1000 до 3000, поиск \"книга\" ===");

            var filteredReport = StoreAnalyticsService.BuildReport(
                categories,
                suppliers,
                products,
                orders,
                minPrice: 1000m,
                maxPrice: 3000m,
                categoryId: 3,
                searchText: "книга",
                pageNumber: 1,
                pageSize: 10);

            PrintCatalog(filteredReport.CatalogPage);

            Console.WriteLine();
            Console.WriteLine("=== Группировка по категории и ценовому диапазону ===");

            foreach (var range in StoreAnalyticsService.BuildPriceRangeReport(categories, products))
            {
                Console.WriteLine(
                    $"{range.CategoryName}: {range.PriceRangeStart:N0} - {range.PriceRangeEnd:N0}, товаров: {range.ProductCount}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Проверки Any, All, FirstOrDefault, Single ===");

            foreach (var line in StoreAnalyticsService.CheckCatalogData(categories, products, 1))
            {
                Console.WriteLine(line);
            }

            Console.WriteLine();
            DemonstrateDeferredExecution(products);

            Console.WriteLine();
            DemonstrateQueryableAndEnumerable(products);

            Console.WriteLine();
            Console.WriteLine("=== Некорректные аргументы ===");

            try
            {
                StoreAnalyticsService.BuildReport(
                    categories,
                    suppliers,
                    products,
                    orders,
                    null,
                    null,
                    null,
                    null,
                    0,
                    5);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.ParamName}");
            }

            Console.ReadLine();
        }

        /// <summary>
        /// Выводит итоговый отчет.
        /// </summary>
        /// <param name="report">Отчет.</param>
        private static void PrintReport(StoreAnalyticsReport report)
        {
            Console.WriteLine("=== Общие показатели ===");
            Console.WriteLine($"Всего товаров: {report.TotalProducts}");
            Console.WriteLine($"Активных товаров: {report.ActiveProducts}");
            Console.WriteLine($"Нет в наличии: {report.OutOfStockProducts}");
            Console.WriteLine($"Стоимость запасов: {report.TotalStockValue:N2}");
            Console.WriteLine($"Средняя цена активных: {FormatPrice(report.AverageActiveProductPrice)}");

            Console.WriteLine();
            Console.WriteLine("=== Каталог, страница 1 (по 5 товаров) ===");
            PrintCatalog(report.CatalogPage);

            Console.WriteLine();
            Console.WriteLine("=== Отчет по категориям ===");

            foreach (var category in report.Categories)
            {
                Console.WriteLine(
                    $"{category.CategoryName}: товаров {category.ProductCount}, "
                    + $"активных {category.ActiveProductCount}, в наличии {category.InStockProductCount}, "
                    + $"остаток {category.TotalStockQuantity}, запасы {category.TotalStockValue:N2}, "
                    + $"средняя {FormatPrice(category.AveragePrice)}, "
                    + $"мин {FormatPrice(category.MinPrice)}, макс {FormatPrice(category.MaxPrice)}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Топ продаж ===");

            foreach (var sale in report.TopSellingProducts)
            {
                Console.WriteLine(
                    $"{sale.ProductName}: продано {sale.TotalQuantity}, "
                    + $"заказов {sale.OrdersCount}, выручка {sale.Revenue:N2}");
            }
        }

        /// <summary>
        /// Выводит страницу каталога.
        /// </summary>
        /// <param name="catalog">Товары каталога.</param>
        private static void PrintCatalog(IEnumerable<ProductCatalogItem> catalog)
        {
            foreach (var item in catalog)
            {
                Console.WriteLine(
                    $"{item.Id,3}. {item.Name} | {item.CategoryName} | {item.SupplierName} | "
                    + $"{item.Price:N2} (с НДС {item.PriceWithTax:N2}) | {item.StockStatus}");
            }
        }

        /// <summary>
        /// Показывает отложенное выполнение и материализованный снимок.
        /// </summary>
        /// <param name="sourceProducts">Исходные товары.</param>
        private static void DemonstrateDeferredExecution(IEnumerable<Product> sourceProducts)
        {
            Console.WriteLine("=== Отложенное выполнение и снимок ===");

            // Работаем с копией, чтобы не менять исходные данные.
            var products = new List<Product>(sourceProducts);

            // Запрос только описан, элементы пока не обрабатываются.
            var cheapProductsQuery = products.Where(product => product.Price < 2000m);

            // ToList() создает снимок на текущий момент.
            var snapshot = cheapProductsQuery.ToList();

            Console.WriteLine(
                $"До добавления: запрос {cheapProductsQuery.Count()}, снимок {snapshot.Count}");

            products.Add(new Product(
                1000,
                "Новый дешевый товар",
                3,
                null,
                500m,
                10,
                true,
                new DateTime(2026, 3, 10)));

            // Запрос выполняется заново при каждом перечислении и видит новый товар.
            // Снимок остался прежним.
            Console.WriteLine(
                $"После добавления: запрос {cheapProductsQuery.Count()}, снимок {snapshot.Count}");
        }

        /// <summary>
        /// Показывает назначение и ограничения AsQueryable() и AsEnumerable().
        /// </summary>
        /// <param name="sourceProducts">Исходные товары.</param>
        private static void DemonstrateQueryableAndEnumerable(IEnumerable<Product> sourceProducts)
        {
            Console.WriteLine("=== AsQueryable() и AsEnumerable() ===");

            // AsQueryable() над коллекцией в памяти не создает SQL-запрос и не переносит
            // вычисления в базу данных. Лямбды превращаются в дерево выражения,
            // но его все равно выполняет провайдер для объектов в памяти.
            // Нужен в редких случаях, когда API требует IQueryable<T>.
            IQueryable<Product> queryable = sourceProducts
                .AsQueryable()
                .Where(product => product.Price > 10000m);

            Console.WriteLine($"Провайдер: {queryable.Provider.GetType().Name}");
            Console.WriteLine($"Товаров дороже 10 000: {queryable.Count()}");

            // AsEnumerable() переводит дальнейшие операторы в LINQ to Objects.
            // Для запросов к базе данных это граница: все, что после нее,
            // выполняется в приложении, поэтому ее нужно ставить как можно позже,
            // когда набор данных уже сокращен.
            var longNames = queryable
                .AsEnumerable()
                .Where(product => product.Name.Length > 10);

            Console.WriteLine($"Из них с названием длиннее 10 символов: {longNames.Count()}");
        }

        /// <summary>
        /// Форматирует цену, которая может отсутствовать.
        /// </summary>
        /// <param name="price">Цена или null.</param>
        /// <returns>Строка для вывода.</returns>
        private static string FormatPrice(decimal? price)
        {
            return price.HasValue ? $"{price.Value:N2}" : "нет данных";
        }
    }
}
