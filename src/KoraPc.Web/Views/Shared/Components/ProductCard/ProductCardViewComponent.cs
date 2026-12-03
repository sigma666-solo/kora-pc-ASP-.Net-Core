using KoraPc.Web.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace KoraPc.Web.Views.Shared.Components;

public class ProductCardViewComponent : ViewComponent
{
    private readonly IKoraRepository _repository;

    public ProductCardViewComponent(IKoraRepository repository)
    {
        _repository = repository;
    }

    public async Task<IViewComponentResult> InvokeAsync(int categoryId, int selectedProductId = 0)
    {
        var products = await _repository.GetProductsByCategoryAsync(categoryId);

        ViewData["SelectedProductId"] = selectedProductId;
        return View(products);
    }
}