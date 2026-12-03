using KoraPc.Web.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace KoraPc.Web.Views.Shared.Components;

public class CategoryListViewComponent : ViewComponent
{
    private readonly IKoraRepository _repository;

    public CategoryListViewComponent(IKoraRepository repository)
    {
        _repository = repository;
    }

    public async Task<IViewComponentResult> InvokeAsync(int activeCategoryId, IDictionary<int, int>? selection = null)
    {
        var categories = await _repository.GetCategoriesAsync();

        ViewData["ActiveCategoryId"] = activeCategoryId;
        ViewData["Selection"] = selection ?? new Dictionary<int, int>();
        return View(categories);
    }
}