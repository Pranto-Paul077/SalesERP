using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Page.Application.Interfaces;
using Page.Core.Entities;
using Page.Infrastructure.Data;

namespace Page.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }


        public List<Product> GetAllProducts()
        {
            return _context.Products.OrderBy(x => x.Name).ToList();
        }


        public List<ProductPackSize> GetPackSizesByProduct(int productId)
        {

            return _context.ProductPackSizes
            .Where(x => x.ProductId == productId)
            .OrderBy(x => x.PackSize)
            .ToList();
        }

        public ProductPackSize GetPackSizeById(int id)
        {
            return _context.ProductPackSizes
                 .FirstOrDefault(x => x.Id==id);
        }

        public Discount GetProductDiscount(int productId)
        {
            return _context.ProductDiscounts
                .Where(x => x.ProductId == productId)
                .Select(x => x.Discount)
                .FirstOrDefault();

        }
    }
}