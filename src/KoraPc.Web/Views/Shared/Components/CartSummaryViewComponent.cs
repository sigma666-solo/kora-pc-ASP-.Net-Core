using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace KoraPc.Web.Views.Shared.Components;

public class CartSummaryViewComponent : ViewComponent
{
    private const string SessionKey = "kora.cart";

    public IViewComponentResult Invoke()
    {
        var cartJson = HttpContext.Session.GetString(SessionKey);
        var cart = string.IsNullOrWhiteSpace(cartJson)
            ? new Dictionary<int, int>()
            : JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson)
                ?? new Dictionary<int, int>();

        ViewData["CartCount"] = cart.Values.Sum();

        return View();
    }
}
