using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace Practise
{
    internal class DataTypeRanges
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("Enter Student Marks");
            int marks = Convert.ToInt32(Console.ReadLine());



            if (marks > 95)
            {
                Console.WriteLine("A+");
            }
            else if (marks >= 75 && marks < 95)
            {
                Console.WriteLine("B+");
            }
            else if (marks >= 50 && marks < 75)
            {
                Console.WriteLine("C+");
            }
            else if (marks >= 35 && marks < 50)
            {
                Console.WriteLine("D+");
            }
            else
            {
                Console.WriteLine("Fail");
            }

            byte s = 255;
           // byte s1 = 256;
            byte s2 = 0;
          //  byte s3 = -1;
            Console.WriteLine("Byte max value :" + Byte.MaxValue); //255
            Console.WriteLine("Byte min value :" + Byte.MinValue);//0
            sbyte b = 0;
            sbyte b1 = -128;
            sbyte b2 = 127;
           // sbyte b3 = 128;
           // sbyte s4 = -129;

            Console.WriteLine("SByte min value :" + SByte.MinValue);//-128
            Console.WriteLine("SByte max value :" + SByte.MaxValue); //127
            Console.WriteLine("Short max value :" + short.MaxValue); //32767
            Console.WriteLine("Short min value :" + short.MinValue);//-32768
            Console.WriteLine("Ushort max value :" + ushort.MaxValue);//65535
            Console.WriteLine("Ushort min value :" + ushort.MinValue);//0
            Console.WriteLine("int min value :" + int.MinValue);//
            Console.WriteLine("int max value :" + int.MaxValue);//
            Console.WriteLine("uint min value :" + uint.MinValue);//
            Console.WriteLine("uint max value :" + uint.MaxValue);//
            Console.WriteLine("long min value" + long.MinValue);//
            Console.WriteLine("long max value" + long.MaxValue);//
            Console.WriteLine("ulong min value" + ulong.MinValue);//
            Console.WriteLine("ulong max value" + ulong.MaxValue);//
            Console.WriteLine("float max value :", +float.MaxValue);//
            Console.WriteLine("float min value:" + float.MinValue);//
            Console.WriteLine("double max value :" + double.MaxValue);//
            Console.WriteLine("double min value :" + double.MinValue);//
            Console.WriteLine("double max value :" + decimal.MaxValue);//
            Console.WriteLine("double min value :" + decimal.MinValue);//

        }
    }
}
