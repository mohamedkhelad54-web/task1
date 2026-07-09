using Microsoft.VisualBasic;
using System;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Formats.Asn1;
using System.Globalization;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome To Islam Carpet Cleaning Services\n");                   
            Console.WriteLine("This offer is valid for 30 days.\n");

            double tax=6.6;
          
            Console.WriteLine("Please Enter Number Of Small of carpets");
            int number_Of_Small = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please Enter Number Of large of carpets");
            int number_Of_large = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Price Per Small Carpets = 25$");
            Console.WriteLine("Price Per Large Carpets = 35$\n");
            Console.WriteLine("The tax rate is 6%\n");

            double cost = number_Of_Small * 25 + number_Of_large * 35;
            double total = cost + tax;
          
            Console.WriteLine($"The Total estimates = {total:C}" );
            
        }
        }



    



}