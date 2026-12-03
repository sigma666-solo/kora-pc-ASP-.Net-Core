using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

using KoraPc.Web.Models;
using KoraPc.Web.Data.Repositories;

namespace KoraPc.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly IKoraRepository _koraRepository; 

        public AdminController(IKoraRepository koraRepository)
        {
            _koraRepository = koraRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? categoryId)//список товаров категории, если найдена (по id)
        {
            var categories = await _koraRepository.GetCategoriesAsync();// получаем список категорий

            if (categories.Count == 0)
            {
                ViewBag.Categories = categories;
                ViewBag.CategoryName = null;
                return View(new List<Product>());
            }

            Category? category;

            if (categoryId is null or <= 0)
            {
                category = categories[0];
            }
            else
            {
                category = categories.FirstOrDefault(c => c.Id == categoryId);
                if (category == null)
                {
                    return NotFound($"Категория с ID {categoryId} не найдена");
                }
            }

            var products = await _koraRepository.GetProductsByCategoryAsync(category.Id);

            ViewBag.Categories = categories;
            ViewBag.CategoryName = category.Name;

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? query)//поиск товара
        {
            ViewBag.SearchQuery = query;

            var products = await _koraRepository.SearchProductsAsync(query ?? string.Empty);
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create (int? categoryId = null)
        {
            var categories = await _koraRepository.GetCategoriesAsync();

            ViewBag.Categories = new SelectList(categories,"Id","Name",categoryId);

            var model = new ProductFormPage
            {
                CategoryId = categoryId ?? categories.FirstOrDefault()?.Id ?? 0
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]//2. Защита от CSRF: Атрибут [ValidateAntiForgeryToken] обязателен для всех POST-запросов, изменяющих данные (в форме <form method="post"> токен подставляется автоматически через Tag Helpers).
        public async Task<IActionResult> Create(ProductFormPage page)
        {
            //Обрабатываем и валидируем фото (если оно было прикреплено)
            (byte[] bytes, string contentType)? photoData = null;

            if (page.Photo != null && page.Photo.Length > 0)
            {
                photoData = await ProcessPhotoAsync(page.Photo);
                if (photoData == null)
                {
                    ModelState.AddModelError(nameof(page.Photo), "Допустимы только JPEG и PNG до 2 МБ.");
                }
            }
            
            if(!ModelState.IsValid)//валидация модели
            {
                var categories = await _koraRepository.GetCategoriesAsync();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", page.CategoryId);
                return View(page);
            }

            //Маппинг в сущность Product
            var product = new Product
            {
                Name = page.Name,
                Brand = page.Brand,
                Description = page.Description,
                Price = page.Price,
                CategoryId = page.CategoryId,
                InStock = page.InStock,
                Socket = page.Socket,
                MemoryType = page.MemoryType,
                FormFactor = page.FormFactor,
                StorageType = page.StorageType,
                Wattage = page.Wattage,
                RecommendedPsuWattage = page.RecommendedPsuWattage,
                PowerRequirement = page.PowerRequirement,
                PhotoBytes = photoData?.bytes,
                PhotoContentType = photoData?.contentType
            };

            await _koraRepository.AddProductAsync(product);//сохранение в бд
            return RedirectToAction(nameof(Index), new { categoryId = product.CategoryId });
        }

        private static async Task<(byte[] bytes, string contentType)?> ProcessPhotoAsync(IFormFile photo)
        {
            const int maxBytes = 2 * 1024 * 1024;

            if (photo.Length > maxBytes)
            {
                return null;
            }

            var contentType = photo.ContentType?.ToLowerInvariant();
            if (contentType is not ("image/jpeg" or "image/png"))
            {
                return null;
            }

            using var memoryStream = new MemoryStream();
            await photo.CopyToAsync(memoryStream);

            return (memoryStream.ToArray(), contentType);
        }

        [HttpGet]
        public async Task<IActionResult> Edit (int id)
        {
            if (id <=0)
            {
                return BadRequest("Некорректный id товара.");
            }

            //Загрузка товара для последующего редактирования
            var product = await _koraRepository.GetProductAsync(id);
            if (product == null)
            {
                return NotFound($"Товар с ID {id} не найден.");
            }

            //Загрузка категорий 
            var categories = await _koraRepository.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories,"Id","Name",product.CategoryId);

            //работа с фото
            if (product.PhotoBytes != null && product.PhotoBytes.Length > 0)
            {
                var contentType = string.IsNullOrWhiteSpace(product.PhotoContentType) 
                    ? "image/png" 
                    : product.PhotoContentType;

                string base64Data = Convert.ToBase64String(product.PhotoBytes);
                ViewBag.ImageDataUrl = $"data:{contentType};base64,{base64Data}";
            }
            //Заполняем ViewModel текущими данными товара
            var page = new ProductFormPage
            {
                Id = product.Id,
                Name = product.Name,
                Brand = product.Brand,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                InStock = product.InStock,
                Socket = product.Socket,
                MemoryType = product.MemoryType,
                FormFactor = product.FormFactor,
                StorageType = product.StorageType,
                Wattage = product.Wattage,
                RecommendedPsuWattage = product.RecommendedPsuWattage,
                PowerRequirement = product.PowerRequirement
            };

            return View(page);
        }

        // POST: /Admin/Edit/5
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(ProductFormPage page)
{
    if (page.Id is not int productId || productId <= 0)
    {
        return BadRequest("Некорректный ID товара.");
    }

    // 1. Загружаем текущий товар из БД (он нужен и для обновления, и чтобы достать старое фото при ошибке валидации)
    var product = await _koraRepository.GetProductAsync(productId);
    if (product == null)
    {
        return NotFound($"Товар с ID {productId} не найден.");
    }

    // 2. Валидируем новое фото, если оно было прикреплено
    (byte[] bytes, string contentType)? newPhotoData = null;
    if (page.Photo != null && page.Photo.Length > 0)
    {
        newPhotoData = await ProcessPhotoAsync(page.Photo);
    }

    // 3. Проверяем валидацию модели (включая возможные ошибки от ProcessPhotoAsync)
    if (!ModelState.IsValid)
    {
        // Восстанавливаем список категорий
        var categories = await _koraRepository.GetCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", page.CategoryId);

        // Восстанавливаем превью текущего фото, чтобы оно не пропало с формы при ошибке
        if (product.PhotoBytes != null && product.PhotoBytes.Length > 0)
        {
            var contentType = string.IsNullOrWhiteSpace(product.PhotoContentType) 
                ? "image/png" 
                : product.PhotoContentType;

            string base64Data = Convert.ToBase64String(product.PhotoBytes);
            ViewBag.ImageDataUrl = $"data:{contentType};base64,{base64Data}";
        }

        return View(page);
    }

    // 4. Обновляем поля сущности
    product.Name = page.Name;
    product.Brand = page.Brand;
    product.Description = page.Description;
    product.Price = page.Price;
    product.CategoryId = page.CategoryId;
    product.InStock = page.InStock;
    product.Socket = page.Socket;
    product.MemoryType = page.MemoryType;
    product.FormFactor = page.FormFactor;
    product.StorageType = page.StorageType;
    product.Wattage = page.Wattage;
    product.RecommendedPsuWattage = page.RecommendedPsuWattage;
    product.PowerRequirement = page.PowerRequirement;
    // Обновляем фото ТОЛЬКО если был загружен новый файл; иначе старое фото остается без изменений
    if (newPhotoData != null)
    {
        product.PhotoBytes = newPhotoData.Value.bytes;
        product.PhotoContentType = newPhotoData.Value.contentType;
    }

    // 5. Сохраняем изменения в PostgreSQL через ваш репозиторий
    await _koraRepository.UpdateProductAsync(product);

    return RedirectToAction(nameof(Index), new { categoryId = product.CategoryId });
    }



   // POST: /Admin/Delete/5
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    if (id <= 0)
    {
        return BadRequest("Некорректный ID товара.");
    }

    // 1. Загружаем товар, так как DeleteProductAsync принимает сущность Product
    var product = await _koraRepository.GetProductAsync(id);
    if (product == null)
    {
        return NotFound($"Товар с ID {id} не найден.");
    }

    // Запоминаем ID категории до удаления, чтобы вернуть пользователя в нужный раздел
    int categoryId = product.CategoryId;

    // 2. Удаляем товар через репозиторий
    bool isDeleted = await _koraRepository.DeleteProductAsync(product);
    if (!isDeleted)
    {
        // На случай, если удаление не удалось (например, ошибка БД или конкурентный доступ)
        TempData["ErrorMessage"] = "Не удалось удалить товар.";
    }

    // 3. Возвращаем на список товаров той же категории
    return RedirectToAction(nameof(Index), new { categoryId });
}

    }
}

