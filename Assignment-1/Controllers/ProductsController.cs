using Assignment_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_1.Controllers
{
    public class ProductsController : Controller
    {
        [HttpGet]
        public IActionResult Test()
        {
            return Content(content: $"Hello from test </br> Bye", contentType: "text/html");
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>()
        {
            new Product() { Id = 1, Name = "Mobile" },
            new Product() { Id = 2, Name = "Tablet" },
        };

            return Json(products);
        }

        public IActionResult GetProductById(int id)
        {
            if (id < 0)
                return BadRequest();
            else if (id == 0)
                return RedirectToAction(nameof(GetProducts));

            return id switch
            {
                1 => Json(new Product() { Id = 1, Name = "Mobile" }),
                2 => Json(new Product() { Id = 2, Name = "Tablet" }),
                _ => NotFound()
            };
        }

        [HttpGet("Products/Test01")]
        public IActionResult TestAttributeRouting()
        {
            return Json($"Hello from testrouting");
        }

        public IActionResult TestRouting(int id)
        {
            return Json($"Hello with id : {id}");
        }

        [HttpGet("json")]
        public IActionResult JsonAction()
        {
            return Json("Hello from json action");
        }

        [HttpGet("ProductCode/{code:int}")]
        public IActionResult GetProductByCode(int code)
        {
            return Json(new Product() { Id = code, Name = "Mobile" });
        }

        [HttpGet]
        public IActionResult GetById([FromQuery] int id, [FromQuery(Name = "id2")] int anotherId)
        {
            return Json(new { id = id, anotherId = anotherId });
        }
    }

}
