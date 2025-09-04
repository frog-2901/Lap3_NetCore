using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.ViewComponents
{
    public class HotProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {

            {
                var hotProducts = new List<string>
            {
                "Nồi cơm điện cao tần Nagakawa NAG0102",
                "Nồi cơm điện cao tần Nagakawa NAG0102",
                "Nồi cơm điện cao tần Nagakawa NAG0102",
                "Nồi cơm điện cao tần Nagakawa NAG0102"
            };

                return View(hotProducts);
            }
        }

    }
}