using Microsoft.AspNetCore.Mvc;

namespace KoraPc.Web.Views.Shared.Components;

public class BuildProgressViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(int selectedCount = 0, int totalCount = 10)
    {
        var safeTotal = Math.Max(totalCount, 1);
        var safeSelected = Math.Clamp(selectedCount, 0, safeTotal);

        ViewData["SelectedCount"] = safeSelected;
        ViewData["TotalCount"] = safeTotal;
        ViewData["ProgressPercent"] = safeSelected * 100 / safeTotal;

        return View();
    }
}