using Microsoft.AspNetCore.Mvc;

namespace GR40331LabsUI.ViewComponents;

public class CartViewComponent:ViewComponent
{
    public IViewComponentResult Invoke()
    { 
        return View(); 
    }
}
