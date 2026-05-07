using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Core.Entities
{
    public class SaleItem
    {
       

        public int Id { get; set; }

        public int SaleId { get; set; }

        public int PackSizeId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total { get; set; }

        public decimal Discount { get; set; }


        public ProductPackSize PackSize { get; set; }

        public decimal FinalTotal { get; set; }
        public virtual Sale Sale { get; set; }
    }
}
