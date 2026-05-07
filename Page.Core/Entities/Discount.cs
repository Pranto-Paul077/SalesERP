using Page.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Page.Core.Entities
{
    public class Discount
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Dis { get; set; }

        public DiscountType Type { get; set; }

        public bool IsPercentage { get; set; }

    }
}
