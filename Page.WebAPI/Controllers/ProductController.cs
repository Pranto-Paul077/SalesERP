using Page.Core.Entities;
using Page.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Page.WebAPI.Controllers
{
    public class ProductController : Controller
    {

        private readonly AppDbContext _context;

        public ProductController()
        {
            _context = new AppDbContext();
        }


        [HttpGet]
        public ActionResult dndex()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetAllProduct()
        {
            var data = _context.Products
                .Where(x => !x.IsDeleted)   
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.ProductColour,
                    x.Description,
                    x.ImagePath
                })
                .ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]

        //public JsonResult DeleteById(int id)
        // {
        //    var data = _context.Products.FirstOrDefault(x => x.Id == id);

        //   if (data == null)
        //       return Json(false);

        //    _context.Products.Remove(data);
        //   _context.SaveChanges();

        //    return Json(true);
        //}

        [HttpPost]
        public JsonResult DeleteById(int id)
        {
            try
            {
                var data = _context.Products.FirstOrDefault(x => x.Id == id);

                if (data == null)
                    return Json(false);

                data.IsDeleted = true;
                _context.SaveChanges();

                return Json(true);
            }
            catch (Exception)
            {
                return Json(false);
            }
        }


        [HttpPost]
        public JsonResult EditById(Product update)
        {
            var data = _context.Products.FirstOrDefault(x => x.Id == update.Id);
            if (data == null) return Json(false);
            data.ProductColour = update.ProductColour;
            data.Description = update.Description;
            data.Name = update.Name;
            _context.SaveChanges();
            return Json(true);
        }


    }



   
}