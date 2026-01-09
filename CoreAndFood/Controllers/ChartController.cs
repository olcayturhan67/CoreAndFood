using CoreAndFood.Data;
using CoreAndFood.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CoreAndFood.Controllers
{
    [AllowAnonymous]
    public class ChartController : Controller
    {
        private readonly Context c;
        public ChartController(Context context)
        {
            c= context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        public IActionResult Index2()
        {
            return View();
        }
        public IActionResult VisualizeProductResult()
        {
            return Json(Prolist());
        }
        public List<Class1> Prolist()
        {
            List<Class1> cs= new List<Class1>();
            cs.Add(new Class1()
            {
                proname="Computer",
                stock=150
            });
            cs.Add(new Class1()
            {
                proname = "LCD",
                stock = 150
            });
            cs.Add(new Class1()
            {
                proname = "usb disk",
                stock = 150
            });
            return cs;  

        }
        [AllowAnonymous]
        public IActionResult Index3()
        {
            return View();
        }
        public IActionResult VisualizeProductResult2()
        {
            return Json(FoodList());
        }
        public List<Class2> FoodList()
        {
            List<Class2> cs2 = new List<Class2>();
            {
                cs2 = c.Foods.Select(x => new Class2
                {
                    foodname = x.FoodName,
                    stock = x.Stock
                }).ToList();
            }
            return cs2;
        }
        public IActionResult Statistic()
        {
            //total Food
            var deger1 = c.Foods.Count();
            ViewBag.d1= deger1;
            //total Categry
            var deger2 = c.Categories.Count();
            ViewBag.d2= deger2;
            //Fruit Count
            var foid = c.Categories.Where(x => x.CategoryName == "meyve").Select(y => y.CategoryID).FirstOrDefault();
            ViewBag.d = foid;
            var deger3 = c.Foods.Where(x => x.CategoryID == foid).Count();
            ViewBag.d3 = deger3;
            //Vegetable Count
            var deger4 = c.Foods.Where(x => x.CategoryID == c.Categories.Where(z => z.CategoryName == "yemek").Select(y => y.CategoryID).FirstOrDefault()).Count();
            ViewBag.d4 = deger4;
            //sum Food
            var deger5= c.Foods.Sum(x=>x.Stock);
            ViewBag.d5 = deger5;
            //Legumes COUNT
            var deger6 = c.Foods.Where(x => x.CategoryID == c.Categories.Where(z => z.CategoryName == "Legumes").Select(y => y.CategoryID).FirstOrDefault()).Count();
            ViewBag.d6 = deger6;
            //sırlama azalana yönde en falasını veririr
            var deger7 = c.Foods.OrderByDescending(x => x.Stock).Select(y => y.FoodName).FirstOrDefault();
            ViewBag.d7 = deger7;
            //bu kısımda a dan z yesılama
            var deger8 = c.Foods.OrderBy(x => x.Stock).Select(y => y.FoodName).FirstOrDefault();
            ViewBag.d8 = deger7;
            //average price
            var deger9 = c.Foods.Average(x => x.Price).ToString("0.00");
            ViewBag.d9 = deger9;

            //total Fruit sayısı
            var deger10p = c.Categories.Where(x => x.CategoryName == "meyve").Select(y => y.CategoryID).FirstOrDefault();
            var deger10 = c.Foods.Where(x => x.CategoryID == deger10p).Sum(z => z.Stock);
            ViewBag.d10 = deger10;
            //sum  vegetable
            var deger11p = c.Categories.Where(x => x.CategoryName == "sebze").Select(y => y.CategoryID).FirstOrDefault();
            var deger11 = c.Foods.Where(x => x.CategoryID == deger11p).Sum(z => z.Stock);
            ViewBag.d11 = deger11;
            //Maksimum Price food
            var deger12 = c.Foods.OrderByDescending(x => x.Price).Select(y => y.FoodName).FirstOrDefault();
            ViewBag.d12 = deger12;



            return View();
        }

    }
}
