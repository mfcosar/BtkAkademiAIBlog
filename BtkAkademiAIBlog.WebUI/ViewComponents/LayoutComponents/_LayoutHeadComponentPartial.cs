using Microsoft.AspNetCore.Mvc;

namespace BtkAkademiAIBlog.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutHeadComponentPartial: ViewComponent
    { // Backend 'i burda ; frontend'i Shared/Components/_LayoutHeadComponentPartial/
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
