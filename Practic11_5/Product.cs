using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic11_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product Phone = new Product(3000, 30);
            Phone.Show();
            Phone.Discount = 15;
            Phone.Show();
        }
    }
}
