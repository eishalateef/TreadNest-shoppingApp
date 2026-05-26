using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPROJECT
{
   public class StoreLocation
    {
        public string Name { get; }
        public string Address { get; }

        public StoreLocation(string name, string address)
        {
            Name = name;
            Address = address;
        }

        public override string ToString() => Name;
    }
}
