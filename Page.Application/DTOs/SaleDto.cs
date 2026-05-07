using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace Page.Application.DTOs
{
    public class SaleDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int Status { get; set; }
        public int PaymentMethod { get; set; }
        public List<SaleItemDto> Items { get; set; }
        public string Remark { get; set; }
        public decimal SaleDiscount { get; set; }
    }
}
