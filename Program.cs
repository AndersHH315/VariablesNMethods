using System;
using System.ComponentModel;
using System.Data;
using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;
namespace VariablesNMethods
{
    class Program
    {
        static void Main(string[] args)
        {
            FizzBuzz fbz = new();
            GrassSeedInc gsInc = new();
            GuessNumber nmb = new();

            // GuessNumber
            //Console.WriteLine(nmb.GuessNmb());
            
            // Fizzbuzz
            Console.WriteLine("Lets play FizzBuzz! Type in 3 number like this 3 4 6 or it will crash");
            var input = Console.ReadLine().Split(' ');
            int x = int.Parse(input[0]), y = int.Parse(input[1]), n = int.Parse(input[2]);
            Console.WriteLine(fbz.fizzbuzz(x, y, n));

            // GrassSeedInc
            Console.WriteLine("Do you want to plant some seeds?");
            Console.WriteLine("Decide the cost of each seed");
            decimal seedCost = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("How many lawns do you want to plant on?");
            int lawns = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine(gsInc.grassSeedInc(seedCost, lawns));

        }
    }
}