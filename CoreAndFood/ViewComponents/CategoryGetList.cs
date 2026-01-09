using CoreAndFood.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CoreAndFood.ViewComponents
{
    public class CategoryGetList:ViewComponent
    {
        private readonly CategoryRepository cr;
        public CategoryGetList(CategoryRepository categoryrepository)
        {
            cr = categoryrepository;
        }

        public IViewComponentResult Invoke()
        {
            var categorylist = cr.TList();
            return View(categorylist);

        }
    }
}
