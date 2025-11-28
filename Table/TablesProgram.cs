using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Table
{
    public class TablesProgram
    {
        public void TwoTable(int num)
        {
            try
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{num}*{i} ={num * i}");
                }
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }
        public void ThreeTable(int num,int n)
        {
            try
            {
                for (int i = 1; i <= n; i++)
                {
                    Console.WriteLine($"{num}*{i} ={num * i}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
