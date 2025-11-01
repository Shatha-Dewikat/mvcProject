using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShShope.Data;
using ShShope.Models;
using ShShope.ViewModels;


namespace ShShope.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        ApplicationDbcontext context = new ApplicationDbcontext();

        public IActionResult Index()
        {
            var products = context.Products.Include(p => p.Category).ToList();
            var productsVm = new List<ProductsViewModel>();

            foreach (var item in products)
            {
                var vm = new ProductsViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    ImageUrl = $"{Request.Scheme}://{Request.Host}/images/{item.Image}",
                    CategoryName = item.Category.Name
                };

                productsVm.Add(vm);
            }


            return View(productsVm);
        }



        public IActionResult Create()
        {
            ViewBag.Categories = context.Categories.ToList();

            return View(new Product());
        }

        public IActionResult Store(Product request, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString(); // rewrw432wrwrw
                fileName += Path.GetExtension(file.FileName); // rewrw432wrwrw.png
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                request.Image = fileName;

                context.Products.Add(request);
                context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = context.Categories.ToList();

            return View("Create", request);
        }
        public IActionResult Update(Product request, IFormFile? file)
        {
            var product = context.Products.Find(request.Id);
            if (product == null) return NotFound();

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;

            if (file != null && file.Length > 0)
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", product.Image);
                if (System.IO.File.Exists(oldFilePath))
                    System.IO.File.Delete(oldFilePath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                product.Image = fileName;
            }

            context.SaveChanges();
            return RedirectToAction("Index");

        }

        public IActionResult Remove(int id)
        {
            var product = context.Products.Find(id);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", product.Image);
            System.IO.File.Delete(filePath);
            context.Products.Remove(product);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);
            ViewBag.Categories = context.Categories.ToList();
            return View(product);
        }



    }
}
