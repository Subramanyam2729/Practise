using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise
{
    public class StudentDetails
    {
        public int Id { get; set; }
        public string studentName { get; set; }
        public int teluguMarks {  get; set; }
        public int hindiMarks { get; set; }
        public int englishMarks { get; set; }
        public int mathsMarks { get; set; }
        public int physicsMarks { get; set; }
        public int socialMarks { get; set; }

        public bool IsPassed()
        {
            return teluguMarks >= 35 && hindiMarks >= 35 && englishMarks >= 35 && mathsMarks >= 35 && physicsMarks >= 35 && socialMarks >= 35;
        }
        public int totalMarks()
        {
            return teluguMarks+hindiMarks+englishMarks+mathsMarks+physicsMarks+socialMarks;
        }
        public double averageMarks()
        {
            return totalMarks()/6;
        }
        public string Grade()
        {
            double value = averageMarks();

            if (value >= 90) return "A+";
            if (value >= 80) return "A";
            if (value >= 70) return "B";
            if (value >= 60) return "C";
            if (value >= 50) return "D";
            if (value >= 35) return "E";

            return "F"; 
        }
    }
    internal class StudentMarks
    {
       static List<StudentDetails> lstStudentDetails=new List<StudentDetails> ();
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter No of Students Details");
            int num = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= num; i++)
            {
                StudentDetails studentDetails = new StudentDetails ();
                studentDetails.Id = i;
                Console.WriteLine("Enter  Student name");
                studentDetails.studentName = Console.ReadLine();
                Console.WriteLine("Enter  Student Telugu marks");
                studentDetails.teluguMarks = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Student Hindi marks");
                studentDetails.hindiMarks = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Student English Marks");
                studentDetails.englishMarks = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Student Maths marks");
                studentDetails.mathsMarks = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Student Physics marks");
                studentDetails.physicsMarks = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Student Social marks");
                studentDetails.socialMarks = Convert.ToInt32(Console.ReadLine());
                lstStudentDetails.Add (studentDetails);
            }
            foreach(var item in lstStudentDetails)
            {
                Console.WriteLine (item.Id);
                Console.WriteLine(item.studentName);
                if (item.IsPassed())
                {
                    Console.WriteLine($"Total Marks:{item.totalMarks()}");
                    Console.WriteLine($"Average marks :{item.averageMarks()}");
                    Console.WriteLine($"Grade :{item.Grade()}");
                    Console.WriteLine("Pass");
                }
                else
                {
                    Console.WriteLine("Better luck next time");
                }
                Console.WriteLine("*********************************");
            }
        }

    }

}
