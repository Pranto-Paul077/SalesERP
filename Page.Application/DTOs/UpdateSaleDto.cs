using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Application.DTOs
{
    public class UpdateSaleDto
    {
        public int Id { get; set; }
        public int PaymentMethod { get; set; }
        public int Status { get; set; }
        public string Remark { get; set; }
        public List<UpdateSaleItemDto> Items { get; set; }
    }
}
