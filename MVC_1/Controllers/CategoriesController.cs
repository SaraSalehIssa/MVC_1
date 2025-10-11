using MVC_1.Data;
using Microsoft.AspNetCore.Mvc;
using MVC_1.Models;

namespace MVC_1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }

        public ViewResult Details(int id)
        {
            var category = context.Categories.Find(id);
            return View("Details", category);
        }

        public ViewResult Create()
        {
            return View("Create", new Category());
        }

        public IActionResult Store(Category request)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Add(request);
                context.SaveChanges();

                return RedirectToAction("Index");
            }
            return View("Create", request);
        }

        public RedirectToActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var category = context.Categories.Find(id);
            return View("Edit", category);
        }

        public IActionResult Update(Category request)
        {
            if (!ModelState.IsValid) 
                return View("Edit", request);

            var category = context.Categories.Find(request.Id);
            if (category == null) 
                return NotFound();

            category.Name = request.Name;
            category.Description = request.Description;
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
