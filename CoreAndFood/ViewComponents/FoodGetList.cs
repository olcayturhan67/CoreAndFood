using CoreAndFood.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CoreAndFood.ViewComponents
{
    public class FoodGetList:ViewComponent
    {
        private readonly FoodRepository fd;
        public FoodGetList(FoodRepository foodrepository)
        {
            fd = foodrepository;
        }

        public IViewComponentResult Invoke() //food lisyi invok ediyoruz
        {
            var foodlist = fd.TList();
            return View(foodlist);

        }
    }
}
