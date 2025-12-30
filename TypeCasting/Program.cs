using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeCasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Boxing: Converting a value type to an object type
            int a = 420;
            String result = a.ToString();
            Console.WriteLine(result);
            //Unboxing: Converting an object type to a value type
            String num = "23";
            int b = int.Parse(num);
            Console.WriteLine(b);
            //Type casting: converting one data type to another
            double d = 22.32;
            int i = Convert.ToInt32(d);
            Console.WriteLine(i);
            Console.ReadLine();



        }
    }
}
