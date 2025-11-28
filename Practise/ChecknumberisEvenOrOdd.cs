using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EvenAndOddnumber;
using System.Threading.Tasks;

namespace Practise
{
    internal class ChecknumberisEvenOrOdd
    {
        public static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a Number");
                int num = Convert.ToInt32(Console.ReadLine());
                EvenAndOddNumber evenAndOddNumber = new EvenAndOddNumber();
                evenAndOddNumber.EvenandOddNumber(num);
                Console.ReadLine();
            }
            catch (Exception ex) 
            {
                throw new Exception($"{ex.Message}", ex);
            }
        }
    }
}
