using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPROJECT
{
    internal class ProductCart
    {

        public string ProductName { get; set; }
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public byte[] ProductImage { get; set; }
        public int ProductQuantity { get; set; }
        public decimal ProductTotal { get; set; }


    }
}
