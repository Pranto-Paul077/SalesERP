using Page.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Core.Entities
{
    public class Sale
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }

        public DateTime Date { get; set; }

        public PaymentMethod PaymentMethod { get; set; }
        public string Remark { get; set; }  
        public OrderStatus Status { get; set; }
        public int? DiscountId { get; set; }
        public virtual Discount Discount { get; set; }
        public decimal SaleDiscount { get; set; }

        public virtual ICollection<SaleItem> Items { get; set; }
    }
}
