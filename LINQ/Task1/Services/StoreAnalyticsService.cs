using System;
using System.Collections.Generic;
using System.Linq;
using StoreAnalytics.Models;

namespace StoreAnalytics.Services
{
    /// <summary>
    /// Формирует отчеты и каталог интернет-магазина с помощью LINQ.
    /// </summary>
    public static class StoreAnalyticsService
    {
        private const decimal VatMultiplier = 1.2m;
        private const decimal PriceRangeStep = 500m;
        private const decimal LuxuryPriceThreshold = 100_000m;
        private const int LowStockThreshold = 5;
        private const int TopSellingCount = 5;
        private const string UnknownSupplierName = "Не указан";
        private const string UnknownCategoryName = "Неизвестная категория";

        /// <summary>
        /// Формирует итоговый отчет по магазину.
        /// </summary>
        /// <param name="categories">Категории.</param>
        /// <param name="suppliers">Поставщики.</param>
        /// <param name="products">Товары.</param>
        /// <param name="orders">Заказы.</param>
        /// <param name="minPrice">Минимальная цена для каталога.</param>
        /// <param name="maxPrice">Максимальная цена для каталога.</param>
        /// <param name="categoryId">Идентификатор категории для каталога.</param>
        /// <param name="searchText">Текст для поиска по названию.</param>
        /// <param name="pageNumber">Номер страницы (с 1).</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <returns>Итоговый отчет.</returns>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если любая входная последовательность равна null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если номер или размер страницы меньше 1.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Возникает, если minPrice больше maxPrice или в данных
        /// есть некорректные товары и строки заказов.
        /// </exception>
        public static StoreAnalyticsReport BuildReport(
            IEnumerable<Category> categories,
            IEnumerable<Supplier> suppliers,
            IEnumerable<Product> products,
            IEnumerable<Order> orders,
            decimal? minPrice,
            decimal? maxPrice,
            int? categoryId,
            string? searchText,
            int pageNumber,
            int pageSize)
        {
            ValidateArguments(
                categories,
                suppliers,
                products,
                orders,
                minPrice,
                maxPrice,
                pageNumber,
                pageSize);

            // Any(): проверяем, есть ли товары с остатком 0.
            // Для тестовых данных результат true (товар "Умные часы").
            // Если таких товаров нет, повторный подсчет не нужен.
            var hasOutOfStockProducts = products.Any(product => product.StockQuantity == 0);

            var outOfStockProducts = hasOutOfStockProducts
                ? products.Count(product => product.StockQuantity == 0)
                : 0;

            // Для пустой последовательности Average() по decimal? вернет null.
            var averageActiveProductPrice = products
                .Where(product => product.IsActive)
                .Select(product => (decimal?)product.Price)
                .Average();

            return new StoreAnalyticsReport(
                products.Count(),
                products.Count(product => product.IsActive),
                outOfStockProducts,
                products.Sum(product => product.Price * product.StockQuantity),
                averageActiveProductPrice,
                BuildCatalogPage(
                    categories,
                    suppliers,
                    products,
                    minPrice,
                    maxPrice,
                    categoryId,
                    searchText,
                    pageNumber,
                    pageSize),
                BuildCategoryReports(categories, products),
                BuildTopSellingProducts(products, orders));
        }

        /// <summary>
        /// Группирует товары по категории и ценовому диапазону с шагом 500.
        /// </summary>
        /// <param name="categories">Категории.</param>
        /// <param name="products">Товары.</param>
        /// <returns>Отчет по ценовым диапазонам.</returns>
        public static IReadOnlyList<CategoryPriceRangeReport> BuildPriceRangeReport(
            IEnumerable<Category> categories,
            IEnumerable<Product> products)
        {
            if (categories == null)
            {
                throw new ArgumentNullException(nameof(categories));
            }

            if (products == null)
            {
                throw new ArgumentNullException(nameof(products));
            }

            // Словарь материализуется один раз: он нужен для быстрых поисков.
            var categoryNames = categories.ToDictionary(
                category => category.Id,
                category => category.Name);

            // Группировка по составному ключу: категория и нижняя граница диапазона.
            return products
                .GroupBy(product => new
                {
                    product.CategoryId,
                    LowerBound = decimal.Floor(product.Price / PriceRangeStep) * PriceRangeStep
                })
                .Select(group => new CategoryPriceRangeReport(
                    GetCategoryName(categoryNames, group.Key.CategoryId),
                    group.Key.LowerBound,
                    group.Key.LowerBound + PriceRangeStep,
                    group.Count()))
                .OrderBy(report => report.CategoryName)
                .ThenBy(report => report.PriceRangeStart)
                .ToList();
        }

        /// <summary>
        /// Выполняет проверки Any, All, FirstOrDefault и Single
        /// и возвращает их результаты в виде строк.
        /// </summary>
        /// <param name="categories">Категории.</param>
        /// <param name="products">Товары.</param>
        /// <param name="categoryIdToFind">Идентификатор категории для Single.</param>
        /// <returns>Строки с результатами проверок.</returns>
        /// <exception cref="InvalidOperationException">
        /// Возникает, если категория с таким идентификатором не найдена
        /// или найдено больше одной категории.
        /// </exception>
        public static IReadOnlyList<string> CheckCatalogData(
            IEnumerable<Category> categories,
            IEnumerable<Product> products,
            int categoryIdToFind)
        {
            if (categories == null)
            {
                throw new ArgumentNullException(nameof(categories));
            }

            if (products == null)
            {
                throw new ArgumentNullException(nameof(products));
            }

            var results = new List<string>();

            // Any(): есть ли товары с остатком 0.
            // Результат для тестовых данных: true.
            var hasOutOfStock = products.Any(product => product.StockQuantity == 0);
            results.Add($"Any: есть товары с остатком 0 - {hasOutOfStock}.");

            // All(): все ли цены неотрицательны.
            // Результат для тестовых данных: true.
            var allPricesNonNegative = products.All(product => product.Price >= 0);
            results.Add($"All: цены всех товаров неотрицательны - {allPricesNonNegative}.");

            // FirstOrDefault(): первый товар дороже 100 000.
            // Результат для тестовых данных: "Рабочая станция" (Id 23).
            // Если бы такого товара не было, вернулся бы null.
            var firstLuxuryProduct = products
                .FirstOrDefault(product => product.Price > LuxuryPriceThreshold);

            results.Add(firstLuxuryProduct == null
                ? $"FirstOrDefault: товаров дороже {LuxuryPriceThreshold:N0} нет."
                : $"FirstOrDefault: первый товар дороже {LuxuryPriceThreshold:N0} - {firstLuxuryProduct.Name}.");

            // Single(): категория по уникальному идентификатору.
            // Для Id 1 результат: "Электроника". Если категории нет или их несколько,
            // Single выбросит InvalidOperationException.
            var category = categories.Single(item => item.Id == categoryIdToFind);
            results.Add($"Single: категория с Id {categoryIdToFind} - {category.Name}.");

            return results;
        }

        /// <summary>
        /// Формирует страницу каталога товаров.
        /// </summary>
        /// <returns>Материализованная страница каталога.</returns>
        private static List<ProductCatalogItem> BuildCatalogPage(
            IEnumerable<Category> categories,
            IEnumerable<Supplier> suppliers,
            IEnumerable<Product> products,
            decimal? minPrice,
            decimal? maxPrice,
            int? categoryId,
            string? searchText,
            int pageNumber,
            int pageSize)
        {
            // Динамическая фильтрация: условия добавляются по очереди.
            // Запрос не выполняется, пока результат не будет перечислен.
            IEnumerable<Product> filteredProducts = products;

            filteredProducts = filteredProducts.Where(product => product.IsActive);

            if (minPrice.HasValue)
            {
                filteredProducts = filteredProducts
                    .Where(product => product.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                filteredProducts = filteredProducts
                    .Where(product => product.Price <= maxPrice.Value);
            }

            if (categoryId.HasValue)
            {
                filteredProducts = filteredProducts
                    .Where(product => product.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredProducts = filteredProducts.Where(product =>
                    product.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            }

            filteredProducts = filteredProducts
                .Where(product => product.StockQuantity > 0);

            // Query syntax: левое соединение товаров с категориями и поставщиками.
            // join ... into + DefaultIfEmpty() оставляют товар, даже если пары нет.
            var catalogQuery =
                from product in filteredProducts
                join category in categories
                    on product.CategoryId equals category.Id
                    into categoryGroup
                from category in categoryGroup.DefaultIfEmpty()
                join supplier in suppliers
                    on product.SupplierId equals (int?)supplier.Id
                    into supplierGroup
                from supplier in supplierGroup.DefaultIfEmpty()
                select new ProductCatalogItem(
                    product.Id,
                    product.Name,
                    category?.Name ?? UnknownCategoryName,
                    supplier?.Name ?? UnknownSupplierName,
                    product.Price,
                    CalculatePriceWithTax(product.Price),
                    GetStockStatus(product.StockQuantity),
                    product.IsActive);

            // Смещение считаем через long, чтобы не получить переполнение int.
            var skipCount = (long)(pageNumber - 1) * pageSize;
            var safeSkipCount = (int)Math.Min(skipCount, int.MaxValue);

            // OrderBy обязателен перед Skip и Take: без явной сортировки порядок
            // элементов не гарантирован, и страницы могут повторять или терять товары.
            // ThenBy по Id нужен, чтобы при одинаковых ценах и названиях порядок
            // оставался детерминированным, а страницы не менялись между запросами.
            // ToList() вызывается только в конце и только для одной страницы.
            // Если вызвать его до фильтров, сортировки и пагинации, весь набор
            // товаров был бы скопирован в память, а все остальные операции
            // работали бы уже с этой лишней копией.
            return catalogQuery
                .OrderBy(item => item.Price)
                .ThenBy(item => item.Name)
                .ThenBy(item => item.Id)
                .Skip(safeSkipCount)
                .Take(pageSize)
                .ToList();
        }

        /// <summary>
        /// Формирует отчет по всем категориям, включая пустые.
        /// </summary>
        /// <returns>Материализованный список отчетов.</returns>
        private static List<CategoryStockReport> BuildCategoryReports(
            IEnumerable<Category> categories,
            IEnumerable<Product> products)
        {
            // GroupJoin работает как левое соединение: категория без товаров
            // остается в результате с пустой группой categoryProducts.
            return categories
                .GroupJoin(
                    products,
                    category => category.Id,
                    product => product.CategoryId,
                    (category, categoryProducts) => new CategoryStockReport(
                        category.Name,
                        categoryProducts.Count(),
                        categoryProducts.Count(product => product.IsActive),
                        categoryProducts.Count(product => product.StockQuantity > 0),
                        categoryProducts.Sum(product => product.StockQuantity),
                        categoryProducts.Sum(product => product.Price * product.StockQuantity),
                        // Проекция в decimal? нужна, чтобы для пустой категории
                        // Average, Min и Max вернули null, а не выбросили исключение.
                        categoryProducts.Select(product => (decimal?)product.Price).Average(),
                        categoryProducts.Select(product => (decimal?)product.Price).Min(),
                        categoryProducts.Select(product => (decimal?)product.Price).Max()))
                .OrderBy(report => report.CategoryName)
                .ToList();
        }

        /// <summary>
        /// Формирует рейтинг самых продаваемых товаров.
        /// </summary>
        /// <returns>Материализованный рейтинг из первых пяти товаров.</returns>
        private static List<ProductSalesReport> BuildTopSellingProducts(
            IEnumerable<Product> products,
            IEnumerable<Order> orders)
        {
            // SelectMany нужен вместо Select, потому что у каждого заказа есть
            // своя коллекция строк. Select вернул бы последовательность коллекций,
            // а SelectMany разворачивает их в одну плоскую последовательность строк.
            var orderLines = orders.SelectMany(
                order => order.Items,
                (order, item) => new
                {
                    OrderId = order.Id,
                    OrderDate = order.CreatedAt,
                    ProductId = item.ProductId,
                    item.Quantity,
                    item.UnitPrice,
                    LineTotal = item.Quantity * item.UnitPrice
                });

            // Обычный (внутренний) Join оставляет только товары, которые есть
            // в строках заказов. Товар, который ни разу не покупали, не попадет
            // в рейтинг, потому что для него нет пары.
            return orderLines
                .Join(
                    products,
                    line => line.ProductId,
                    product => product.Id,
                    (line, product) => new
                    {
                        line.OrderId,
                        line.ProductId,
                        ProductName = product.Name,
                        line.Quantity,
                        line.LineTotal
                    })
                .GroupBy(sale => new { sale.ProductId, sale.ProductName })
                .Select(group => new ProductSalesReport(
                    group.Key.ProductId,
                    group.Key.ProductName,
                    group.Sum(sale => sale.Quantity),
                    // Distinct() нужен, потому что товар может встречаться в одном
                    // заказе несколько раз. Без него считались бы строки, а не заказы.
                    group.Select(sale => sale.OrderId).Distinct().Count(),
                    group.Sum(sale => sale.LineTotal)))
                .OrderByDescending(report => report.Revenue)
                .ThenByDescending(report => report.TotalQuantity)
                .ThenBy(report => report.ProductName)
                .ThenBy(report => report.ProductId)
                .Take(TopSellingCount)
                .ToList();
        }

        /// <summary>
        /// Проверяет входные аргументы и данные.
        /// </summary>
        private static void ValidateArguments(
            IEnumerable<Category> categories,
            IEnumerable<Supplier> suppliers,
            IEnumerable<Product> products,
            IEnumerable<Order> orders,
            decimal? minPrice,
            decimal? maxPrice,
            int pageNumber,
            int pageSize)
        {
            if (categories == null)
            {
                throw new ArgumentNullException(nameof(categories));
            }

            if (suppliers == null)
            {
                throw new ArgumentNullException(nameof(suppliers));
            }

            if (products == null)
            {
                throw new ArgumentNullException(nameof(products));
            }

            if (orders == null)
            {
                throw new ArgumentNullException(nameof(orders));
            }

            if (pageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pageNumber),
                    "Номер страницы должен быть не меньше 1.");
            }

            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pageSize),
                    "Размер страницы должен быть не меньше 1.");
            }

            if (minPrice > maxPrice)
            {
                throw new ArgumentException(
                    "Минимальная цена не может быть больше максимальной.",
                    nameof(minPrice));
            }

            ValidateProducts(products);
            ValidateOrders(orders);
        }

        /// <summary>
        /// Проверяет, что у товаров нет отрицательных цен и остатков.
        /// </summary>
        private static void ValidateProducts(IEnumerable<Product> products)
        {
            // All(): true, если цены всех товаров неотрицательны.
            // Для тестовых данных результат true, исключение не возникает.
            if (!products.All(product => product.Price >= 0))
            {
                var invalidProduct = products.First(product => product.Price < 0);

                throw new ArgumentException(
                    $"Товар \"{invalidProduct.Name}\" (Id {invalidProduct.Id}) имеет отрицательную цену.",
                    nameof(products));
            }

            var negativeStockProduct = products
                .FirstOrDefault(product => product.StockQuantity < 0);

            if (negativeStockProduct != null)
            {
                throw new ArgumentException(
                    $"Товар \"{negativeStockProduct.Name}\" (Id {negativeStockProduct.Id}) имеет отрицательный остаток.",
                    nameof(products));
            }
        }

        /// <summary>
        /// Проверяет, что строки заказов содержат корректные количество и цену.
        /// </summary>
        private static void ValidateOrders(IEnumerable<Order> orders)
        {
            var invalidLine = orders
                .SelectMany(
                    order => order.Items,
                    (order, item) => new { OrderId = order.Id, Item = item })
                .FirstOrDefault(line =>
                    line.Item.Quantity <= 0 || line.Item.UnitPrice < 0);

            if (invalidLine != null)
            {
                throw new ArgumentException(
                    $"Заказ {invalidLine.OrderId}: строка с товаром {invalidLine.Item.ProductId} "
                    + "содержит недопустимое количество или цену.",
                    nameof(orders));
            }
        }

        /// <summary>
        /// Рассчитывает цену с НДС 20% с округлением до двух знаков.
        /// </summary>
        private static decimal CalculatePriceWithTax(decimal price)
        {
            return decimal.Round(
                price * VatMultiplier,
                2,
                MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Определяет текстовый статус остатка.
        /// </summary>
        private static string GetStockStatus(int stockQuantity)
        {
            return stockQuantity switch
            {
                <= 0 => "Нет в наличии",
                <= LowStockThreshold => "Мало осталось",
                _ => "В наличии"
            };
        }

        /// <summary>
        /// Возвращает название категории или текст для неизвестной категории.
        /// </summary>
        private static string GetCategoryName(
            IReadOnlyDictionary<int, string> categoryNames,
            int categoryId)
        {
            return categoryNames.TryGetValue(categoryId, out var name)
                ? name
                : UnknownCategoryName;
        }
    }
}
