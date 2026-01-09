using CoreAndFood.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CoreAndFood.ViewComponents
{
    public class FoodListByCategory:ViewComponent
    {
        private readonly FoodRepository fd;
        public FoodListByCategory(FoodRepository foodrepository)
        {
            fd = foodrepository;
        }

        public IViewComponentResult Invoke(int id) //food lisyi invok ediyoruz
        {
            // burda hata veri, sid sadece 1 değeri atamış oluyoruz id = 1;
            var foodlist = fd.List(x=>x.CategoryID==id);
            return View(foodlist);

        }
    }
}
