using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShShope.Data;
using ShShope.Models;

namespace ShShope.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        ApplicationDbcontext context = new ApplicationDbcontext();

        public IActionResult Index()
        {
            var cats = context.Categories.ToList();
            return View(cats);
        }
        public IActionResult Store(Category request)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", request);
            }
            context.Categories.Add(request);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
public IActionResult Create()
        {
            return View(new Category());
        }
        public IActionResult Edit(int id)
        {

            var cate = context.Categories.Find(id);
            return View(cate);
        }
        public IActionResult Update(Category request)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", request);
            }

            var cate = context.Categories.Find(request.Id); 
            if (cate == null)
            {
                return NotFound();
            }

            cate.Name = request.Name;
            context.Categories.Update(cate);
            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Remove(int id)
        {
            var cate = context.Categories.Find(id);
          
                context.Categories.Remove(cate);
                context.SaveChanges();
            
            return RedirectToAction(nameof(Index));
        }
    }
}
