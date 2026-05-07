using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Application.DTOs
{
    public class SaleSummaryDto
    {
        public int Id { get; set; }
        public string Customer { get; set; }
        public int PaymentMethod { get; set; } 
        public int Status { get; set; }        
        public string Remark { get; set; }
        public int TotalQty { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
