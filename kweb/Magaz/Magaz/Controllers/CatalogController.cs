using Magaz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Magaz.Controllers
{
    public class CatalogController : Controller
    {
        private readonly HttpClient _httpClient;

        public CatalogController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Api");
        }

        [HttpGet]
        public async Task<IActionResult> Catalog(
        int? categoryId,
        string searchTerm,
        string sortOrder,
        List<string> cpu,        // Множественный выбор
        List<string> gpu,        // Множественный выбор
        List<int> ram,           // Множественный выбор (изменено на List<int>)
        List<string> os,         // Множественный выбор
        List<string> storage,    // Множественный выбор
        List<string> screenType, // Множественный выбор
        List<string> smartTv,    // Множественный выбор
        List<string> screenResolution, // Множественный выбор
        List<string> audioType)  // Множественный выбор
        {
            var categories = await _httpClient.GetFromJsonAsync<List<Category>>("/api/categories");
            ViewBag.CategoryOptions = categories.Select(c => new SelectListItem
            {
                Value = c.IdCategory.ToString(),
                Text = c.NameCategory,
                Selected = c.IdCategory == categoryId
            }).ToList();

            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SortOrder = sortOrder;

            // Сохраняем выбранные фильтры для отображения в форме
            ViewBag.SelectedCpu = cpu ?? new List<string>();
            ViewBag.SelectedGpu = gpu ?? new List<string>();
            ViewBag.SelectedRam = ram ?? new List<int>();
            ViewBag.SelectedOs = os ?? new List<string>();
            ViewBag.SelectedStorage = storage ?? new List<string>();
            ViewBag.SelectedScreenType = screenType ?? new List<string>();
            ViewBag.SelectedSmartTv = smartTv ?? new List<string>();
            ViewBag.SelectedScreenResolution = screenResolution ?? new List<string>();
            ViewBag.SelectedAudioType = audioType ?? new List<string>();

            var products = await _httpClient.GetFromJsonAsync<List<Product>>("/api/products");

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();

            if (!string.IsNullOrEmpty(searchTerm))
                products = products.Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();

            // --- Фильтры ---
            if (categoryId == 1) // Laptops
            {
                var laptops = await _httpClient.GetFromJsonAsync<List<Laptop>>("/api/laptops");
                var ids = laptops.Where(l =>
                    (cpu == null || cpu.Count == 0 || cpu.Contains(l.Cpu)) &&
                    (gpu == null || gpu.Count == 0 || gpu.Contains(l.Gpu)) &&
                    (storage == null || storage.Count == 0 || storage.Contains(l.Storage)) &&
                    (os == null || os.Count == 0 || os.Contains(l.Os)) &&
                    (ram == null || ram.Count == 0 || ram.Contains(l.Ram)))
                    .Select(l => l.ProductId)
                    .ToHashSet();

                products = products.Where(p => ids.Contains(p.IdProduct)).ToList();

                ViewBag.AvailableCpu = laptops.Select(l => l.Cpu).Distinct().ToList();
                ViewBag.AvailableGpu = laptops.Select(l => l.Gpu).Distinct().ToList();
                ViewBag.AvailableRam = laptops.Select(l => l.Ram).Distinct().ToList();
                ViewBag.AvailableOs = laptops.Select(l => l.Os).Distinct().ToList();
                ViewBag.AvailableStorage = laptops.Select(l => l.Storage).Distinct().ToList();
            }
            else if (categoryId == 2) // Computers
            {
                var comps = await _httpClient.GetFromJsonAsync<List<Computer>>("/api/computers");
                var ids = comps.Where(c =>
                    (cpu == null || cpu.Count == 0 || cpu.Contains(c.Cpu)) &&
                    (gpu == null || gpu.Count == 0 || gpu.Contains(c.Gpu)) &&
                    (storage == null || storage.Count == 0 || storage.Contains(c.Storage)) &&
                    (os == null || os.Count == 0 || os.Contains(c.Os)) &&
                    (ram == null || ram.Count == 0 || ram.Contains(c.Ram)))
                    .Select(c => c.ProductId)
                    .ToHashSet();

                products = products.Where(p => ids.Contains(p.IdProduct)).ToList();

                ViewBag.AvailableCpu = comps.Select(c => c.Cpu).Distinct().ToList();
                ViewBag.AvailableGpu = comps.Select(c => c.Gpu).Distinct().ToList();
                ViewBag.AvailableRam = comps.Select(c => c.Ram).Distinct().ToList();
                ViewBag.AvailableOs = comps.Select(c => c.Os).Distinct().ToList();
                ViewBag.AvailableStorage = comps.Select(c => c.Storage).Distinct().ToList();
            }
            else if (categoryId == 3) // Phones
            {
                var phones = await _httpClient.GetFromJsonAsync<List<Phone>>("/api/phones");
                var ids = phones.Where(ph =>
                    (os == null || os.Count == 0 || os.Contains(ph.Os)) &&
                    (storage == null || storage.Count == 0 || storage.Contains(ph.Storage)))
                    .Select(ph => ph.ProductId)
                    .ToHashSet();

                products = products.Where(p => ids.Contains(p.IdProduct)).ToList();

                ViewBag.AvailableOs = phones.Select(ph => ph.Os).Distinct().ToList();
                ViewBag.AvailableStorage = phones.Select(ph => ph.Storage).Distinct().ToList();
            }
            else if (categoryId == 4) // TVs
            {
                var tvs = await _httpClient.GetFromJsonAsync<List<Tv>>("/api/tvs");
                var ids = tvs.Where(tv =>
                    (screenType == null || screenType.Count == 0 || screenType.Contains(tv.ScreenType)) &&
                    (screenResolution == null || screenResolution.Count == 0 || screenResolution.Contains(tv.ScreenResolution)) &&
                    (smartTv == null || smartTv.Count == 0 || smartTv.Contains(tv.SmartTv)))
                    .Select(tv => tv.ProductId)
                    .ToHashSet();

                products = products.Where(p => ids.Contains(p.IdProduct)).ToList();

                ViewBag.AvailableScreenType = tvs.Select(tv => tv.ScreenType).Distinct().ToList();
                ViewBag.AvailableScreenResolution = tvs.Select(tv => tv.ScreenResolution).Distinct().ToList();
                ViewBag.AvailableSmartTv = tvs.Select(tv => tv.SmartTv).Distinct().ToList();
            }
            else if (categoryId == 5) // Audio
            {
                var audios = await _httpClient.GetFromJsonAsync<List<AudioDevice>>("/api/audiodevices");
                var ids = audios.Where(a =>
                    (audioType == null || audioType.Count == 0 || audioType.Contains(a.AudioType)))
                    .Select(a => a.ProductId)
                    .ToHashSet();

                products = products.Where(p => ids.Contains(p.IdProduct)).ToList();

                ViewBag.AvailableAudioType = audios.Select(a => a.AudioType).Distinct().ToList();
            }
            else if (categoryId == 6) // Tablets
            {
                var tabs = await _httpClient.GetFromJsonAsync<List<Tablet>>("/api/tablets");
                var ids = tabs.Where(t =>
                    (os == null || os.Count == 0 || os.Contains(t.Os)) &&
                    (storage == null || storage.Count == 0 || storage.Contains(t.Storage)))
                    .Select(t => t.ProductId)
                    .ToHashSet();

                products = products.Where(p => ids.Contains(p.IdProduct)).ToList();

                ViewBag.AvailableOs = tabs.Select(t => t.Os).Distinct().ToList();
                ViewBag.AvailableStorage = tabs.Select(t => t.Storage).Distinct().ToList();
            }

            // --- Сортировка ---
            products = sortOrder switch
            {
                "PriceAsc" => products.OrderBy(p => p.Price).ToList(),
                "PriceDesc" => products.OrderByDescending(p => p.Price).ToList(),
                _ => products
            };

            return View(products);
        }

        // --- Детали товара ---
        [HttpGet]
        public async Task<IActionResult> DetailsProduct(int id)
        {
            var response = await _httpClient.GetAsync($"/api/products/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var product = await response.Content.ReadFromJsonAsync<Product>();
            if (product == null)
                return NotFound();

            object details = null;

            // Получаем все записи из соответствующих таблиц и находим по ProductId
            switch (product.CategoryId)
            {
                case 1: // Laptops
                    var laptops = await _httpClient.GetFromJsonAsync<List<Laptop>>("/api/laptops");
                    details = laptops?.FirstOrDefault(l => l.ProductId == product.IdProduct);
                    break;
                case 2: // Computers
                    var computers = await _httpClient.GetFromJsonAsync<List<Computer>>("/api/computers");
                    details = computers?.FirstOrDefault(c => c.ProductId == product.IdProduct);
                    break;
                case 3: // Phones
                    var phones = await _httpClient.GetFromJsonAsync<List<Phone>>("/api/phones");
                    details = phones?.FirstOrDefault(p => p.ProductId == product.IdProduct);
                    break;
                case 4: // TVs
                    var tvs = await _httpClient.GetFromJsonAsync<List<Tv>>("/api/tvs");
                    details = tvs?.FirstOrDefault(t => t.ProductId == product.IdProduct);
                    break;
                case 5: // Audio
                    var audioDevices = await _httpClient.GetFromJsonAsync<List<AudioDevice>>("/api/audiodevices");
                    details = audioDevices?.FirstOrDefault(a => a.ProductId == product.IdProduct);
                    break;
                case 6: // Tablets
                    var tablets = await _httpClient.GetFromJsonAsync<List<Tablet>>("/api/tablets");
                    details = tablets?.FirstOrDefault(t => t.ProductId == product.IdProduct);
                    break;
            }

            // --- Получаем отзывы и статистику ---
            var reviewsResponse = await _httpClient.GetAsync($"/api/reviews/product/{id}");
            List<Review> reviews = new List<Review>();

            if (reviewsResponse.IsSuccessStatusCode)
            {
                reviews = await reviewsResponse.Content.ReadFromJsonAsync<List<Review>>() ?? new List<Review>();
            }

            // Вычисляем средний рейтинг и количество отзывов
            var averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            var reviewCount = reviews.Count;

            // Передаем данные в ViewBag
            ViewBag.Reviews = reviews;
            ViewBag.AverageRating = averageRating;
            ViewBag.ReviewCount = reviewCount;
            ViewBag.Details = details;

            return View(product);
        }

    }
}