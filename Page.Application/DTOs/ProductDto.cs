using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Application.DTOs
{
   public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public decimal Dis { get; set; }
        public bool Isp { get; set; }
    }
}
