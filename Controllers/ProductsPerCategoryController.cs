using Microsoft.AspNetCore.Mvc;
using AdventureWorksAjaxDemo.Models; // tu espacio de nombres de modelos
using System.Linq;

namespace AdventureWorksAjaxDemo.Controllers
{
    public class ProductsPerCategoryController : Controller
    {
        private readonly AdventureWorksContext _context;

        public ProductsPerCategoryController(AdventureWorksContext context)
        {
            _context = context;
        }

        // Acción para cargar la vista con las categorías
        public IActionResult Index()
        {
            var categories = _context.ProductCategories.ToList();
            return View(categories);
        }

        // Acción Ajax para obtener productos según la categoría seleccionada
        [HttpGet]
        public IActionResult GetProductsByCategory(int categoryId)
        {
            var products = _context.Products
                .Where(p => p.ProductCategoryID == categoryId)
                .Select(p => new {
                    p.ProductId,
                    p.Name,
                    p.ListPrice,
                    p.Color
                }).ToList();

            return Json(products);
        }
    }
}
