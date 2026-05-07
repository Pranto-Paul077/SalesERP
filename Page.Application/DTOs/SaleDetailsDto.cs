using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Application.DTOs
{
    public class SaleDetailsDto
    {
        public int SaleId { get; set; }
        public string Customer { get; set; }
        public string Product { get; set; }
        public string PackSize { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public int PaymentMethod { get; set; }
        public int Status { get; set; }
        public string Remark { get; set; }
    }
}
