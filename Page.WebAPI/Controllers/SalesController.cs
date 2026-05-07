using System;
using System.Linq;
using System.Web.Mvc;
using Page.Application.DTOs;
using Page.Application.Interfaces;
using Page.Application.Services;
using Page.Core.Entities;
using Page.Core.Enums;
using Page.Infrastructure.Data;
using Page.Infrastructure.Repositories;

namespace Page.Web.Controllers
{
    public class SalesController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ISaleRepository _saleRepo;
        private readonly SaleService _saleService;

        public SalesController()
        {
            var context = new AppDbContext();

            _productRepo = new ProductRepository(context);
            _saleRepo = new SaleRepository(context);
            _saleService = new SaleService();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult Details(int id)
        {
            var sale = _saleRepo.GetById(id);

            if (sale == null)
                return HttpNotFound();

            return View(sale);
        }

        
        [HttpGet]
        public JsonResult GetAllCustomers()
        {
            using (var context = new AppDbContext())
            {
                var data = context.Customers
                    .Select(x => new
                    {
                        id = x.Id,
                        name = x.Name
                    }).ToList();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult GetAllProducts()
        {
            using (var context = new AppDbContext())
            {
                var data = context.Database.SqlQuery<ProductDto>(@"
            SELECT 
                p.Id,
                p.Name,
                ISNULL(d.Dis, 0) AS Dis,
                CAST(1 AS BIT) AS Isp
            FROM Products p
            LEFT JOIN ProductDiscounts pd ON p.Id = pd.ProductId
            LEFT JOIN Discounts d ON pd.DiscountId = d.Id
        ").ToList();

                return Json(data.Select(x => new {
                    id = x.Id,
                    name = x.Name,
                    dis = x.Dis,
                    isp = x.Isp
                }), JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult GetPackSizes(int productId)
        {
            var data = _productRepo.GetPackSizesByProduct(productId)
                .Select(x => new
                {
                    id = x.Id,
                    packSize = x.PackSize
                }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        
        [HttpGet]
        public JsonResult GetPackInfo(int packSizeId)
        {
            var pack = _productRepo.GetPackSizeById(packSizeId);

            if (pack == null)
                return Json(null, JsonRequestBehavior.AllowGet);

            return Json(new
            {
                price = pack.UnitPrice,
                stock = pack.Stock
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
      
        public JsonResult SaveSale(SaleDto dto)
        {
            using (var context = new AppDbContext())
            {
                var service = new SaleService();

                var sale = service.CreateSale(dto);

                context.Sales.Add(sale);
                context.SaveChanges();

                return Json(new { success = true });
            }
        }


        [HttpGet]
        public JsonResult GetAllSales()
        {
            using (var context = new AppDbContext())
            {
                var data = context.Sales.Select(s => new
                {
                    s.Id,
                    Customer = s.Customer.Name,
                    s.PaymentMethod,
                    s.Status,
                    s.Remark,

                    TotalQty = s.Items.Sum(i => i.Quantity),
                    TotalAmount = s.Items.Sum(i => i.Total),
                    Discount = s.Items.Sum(i => i.Discount),     
                    Final = s.Items.Sum(i => i.FinalTotal)       
                }).ToList();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult GetSaleDetails(int id)
        {
            using (var context = new AppDbContext())
            {
                var data = context.SaleItems
                    .Where(x => x.SaleId == id)
                    .Select(x => new
                    {
                        x.SaleId,
                        Customer = x.Sale.Customer.Name,
                        x.Sale.PaymentMethod,
                        x.Sale.Status,
                        x.Sale.Remark,

                        Product = x.PackSize.Product.Name,
                        PackSize = x.PackSize.PackSize,
                        x.UnitPrice,
                        x.Quantity,
                        x.Total,

                        Discount = x.Discount,          
                Final = x.FinalTotal             

            }).ToList();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult DeleteSale(int id)
        {
            try
            {
                _saleRepo.Delete(id);
                _saleRepo.Save();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

       
        [HttpPost]
        public JsonResult UpdateStatus(int id, int status)
        {
            try
            {
                var sale = _saleRepo.GetById(id);

                if (sale == null)
                    return Json(new { success = false, message = "Sale not found" });

                sale.Status = (OrderStatus)status;

                _saleRepo.Save();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetSaleDiscount()
        {
            using (var context = new AppDbContext())
            {
                var d = context.Discounts
                    .Where(x => x.Type == DiscountType.Sale)
                    .Select(x => new
                    {
                        dis = x.Dis,
                        isp = true
                    })
                    .FirstOrDefault();

                return Json(d, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateSale(SaleDto dto)
        {
            try
            {
                var sale = _saleRepo.GetById(dto.Id);

                if (sale == null)
                    return Json(new { success = false, message = "Sale not found" });

                sale.Status = (OrderStatus)dto.Status;
                sale.PaymentMethod = (PaymentMethod)dto.PaymentMethod;
                sale.Remark = dto.Remark;

                foreach (var item in dto.Items)
                {
                    var dbItem = sale.Items.FirstOrDefault(x => x.Id == item.Id);

                    if (dbItem != null)
                    {
                        var total = item.Quantity * dbItem.UnitPrice;

                        dbItem.Quantity = item.Quantity;
                        dbItem.Total = total;

                       
                        dbItem.FinalTotal = total - dbItem.Discount;
                    }
                }

                _saleRepo.Save();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}