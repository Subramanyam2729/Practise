using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvenAndOddnumber
{
    public class EvenAndOddNumber
    {
        public void EvenandOddNumber(int num)
        {
            try
            {
                if (num > 0) 
                {
                    if (num % 2 == 0)
                    {
                        Console.WriteLine($"{num} is Even Number");
                    }
                    else
                    {
                        Console.WriteLine($"{num} is Odd Number");
                    }
                }
                else
                {
                    Console.WriteLine("number must be Greather than Zero");
                }
            }
            catch (Exception ex) { throw ex; }
        }
    }
}
