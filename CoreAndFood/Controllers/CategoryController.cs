using CoreAndFood.Data.Models;
using CoreAndFood.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;

namespace CoreAndFood.Controllers
{
    //
    public class CategoryController : Controller
    {
        
        private readonly CategoryRepository _cr;
        private readonly Context c;
        
        public CategoryController(CategoryRepository cr, Context context)
        {
            _cr = cr;
            c = context;
        }
        //[Authorize]
        public IActionResult Index(string p)
        {
            if(!string.IsNullOrEmpty(p))
            {
                return View(_cr.List(x=>x.CategoryName==p));
            }
            return View(_cr.TList());



        }
        
        [HttpGet]
        public  IActionResult AddCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCategory(Category p)
        {
            _cr.TAdd(p);
            return RedirectToAction("Index");
        }
        
        [HttpGet]
        public IActionResult CategoryGet(int id)
        {

            var x = _cr.TGet(id);
        
            return View(x);
        }
        [HttpPost]
        public IActionResult CategoryUpdate(Category p)
        {
            var x=_cr.TGet(p.CategoryID);
            x.CategoryName = p.CategoryName;
            x.CategoryDescription = p.CategoryDescription;
            x.Status = true;
            _cr.TUpdate(x);

            return RedirectToAction("Index");
        }
        public IActionResult DeletedCategory(int id)
        {

            //kategori silinirse altındakşi foodların hepsini slierrrrr
            var foods = c.Foods.Where(x => x.CategoryID == id).ToList();
            c.Foods.RemoveRange(foods);

            //sasdece belirtilen categori silinir

            
            var x = _cr.TGet(id); //veriyi silmek yok veriyi alıp ilk önce true değerinde forse döndürür
            x.Status=false;
            _cr.TUpdate(x);
            return RedirectToAction("Index");

        }

    }
}
