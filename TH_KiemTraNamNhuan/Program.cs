using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TH_KiemTraNamNhuan
{
    internal class Program
    {
        static void Main(string[] args)
        {
//Những năm chia hết cho 4 mà không chia hết cho 100 là năm nhuận
//Những năm chia hết cho 100 mà không chia hết cho 400 thì KHÔNG PHẢI là năm nhuận
//Những năm chia hết đồng thời cho 100 và 400 là năm nhuận
  
            Console.Write("Nhap vao nam: ");
            int year= Convert.ToInt32(Console.ReadLine());
            bool isLeapYear = false;
            if ((year %  4 == 0)&& (year % 100 != 0))
                {
                isLeapYear = true;
            }
            if ((year % 100 == 0) && (year % 400 == 0))
            {
                isLeapYear = true;
            }
            if (isLeapYear)
            { 
                Console.WriteLine("{0} is a leap year", + year); 
            }
            else 
            { 
                Console.WriteLine("{0} is NOT a leap year", + year); 
            }
        }
    }
}
