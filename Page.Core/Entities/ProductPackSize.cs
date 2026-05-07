using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Core.Entities
{
    public class ProductPackSize
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public string PackSize { get; set; }
        public decimal UnitPrice { get; set; }

        public int Stock { get; set; }
    }
}
