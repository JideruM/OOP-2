using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace OOP_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Phone phone = new Phone("Samsung", 37);
            phone.UsePhone();
            phone.UsePhone1();
        }
    }
}
