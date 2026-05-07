using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using Page.Core.Entities;

namespace Page.Application.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();
        List<ProductPackSize> GetPackSizesByProduct(int productId);
        ProductPackSize GetPackSizeById(int id);
        Discount GetProductDiscount(int productId);
    }
}
