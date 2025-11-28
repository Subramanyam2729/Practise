using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Table;

namespace Practise
{
    internal class TwoTable
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a number :");
            int num=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Range");
            int range = Convert.ToInt32(Console.ReadLine());
            TablesProgram tablesProgram = new TablesProgram();
            tablesProgram.TwoTable(num);  // only perticular table
            tablesProgram.ThreeTable(num, range);  //table with range
            Console.ReadLine();
        }
    }
}
