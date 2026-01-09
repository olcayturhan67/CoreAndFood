using CoreAndFood.Data.Models;
using CoreAndFood.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using System.Linq;
using X.PagedList.Extensions;

namespace CoreAndFood.Controllers
{
    public class FoodController : Controller
    {
        private readonly FoodRepository _fd;
        private readonly Context _c;

        public FoodController(FoodRepository fd,Context c)
        {
            _fd = fd;
            _c = c;

        }
        public IActionResult Index(int page=1)
        {

            return View(_fd.TList("category").ToPagedList(page,10)); //Dı kaydıındaki Category Sınıflarını import edeceğiz
        }
        //addfood
        [HttpGet]
        public IActionResult AddFood()
        {
            List<SelectListItem> values=(from x in _c.Categories.ToList()
                                         select new SelectListItem
                                         {
                                             Text=x.CategoryName,
                                             Value=x.CategoryID.ToString(),
                                         }).ToList();
            ViewBag.v1 = values;
            return View();

        }
        [HttpPost]
        public IActionResult AddFood(UrunEkle p)
        {
            Food f = new Food();
             if(p.ImageUrl!=null)
             {
                var extension = Path.GetExtension(p.ImageUrl.FileName);
                var newimagename = Guid.NewGuid() + extension;
                var location = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot","Resimler",newimagename);
                using (var stream = new FileStream(location, FileMode.Create))
                {
                    p.ImageUrl.CopyTo(stream);

                }
               
                f.ImageUrl= newimagename;
             }
            f.FoodName = p.FoodName;
            f.Price= p.Price;
            f.Description= p.Description;
            f.Stock= p.Stock;
            f.CategoryID = p.CategoryID;

            _fd.TAdd(f);
            return RedirectToAction("Index");

        }
        public IActionResult DeletedFood(int id)
        {
            _fd.TDelete(new Food { FoodID = id });
            return RedirectToAction("Index");

        }
        [HttpGet]
        public IActionResult FoodGet(int id)
        {
            List<SelectListItem> values=(from category in _c.Categories.ToList()
                                         select new SelectListItem
                                         {
                                             Text=category.CategoryName,
                                             Value=category.CategoryID.ToString(),
                                         }).ToList();
            ViewBag.v1 = values;
            var x = _fd.TGet(id);
            return View(x);

        }
        [HttpPost]
        public IActionResult FoodUpdate(Food p)
        {
            var x = _fd.TGet(p.FoodID);
            x.FoodName = p.FoodName;
            x.Stock = p.Stock;
            x.Price = p.Price;
            x.CategoryID = p.CategoryID;
            x.ImageUrl = p.ImageUrl;
            x.Description = p.Description;
            _fd.TUpdate(x);
            return RedirectToAction("Index");

        }

    }
}
