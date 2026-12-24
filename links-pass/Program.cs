using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace links_pass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            int y = 12;

            Console.WriteLine($"исходные значения: x = {x}, y = {y}");

            SwapWithoutRef(x, y);
            Console.WriteLine($"после swapwithoutref: x = {x}, y = {y}");

            Console.WriteLine();

            SwapWithRef(ref x, ref y);
            Console.WriteLine($"после SwapWithoutRef: x = {x}, y = {y}");
        }
        static void SwapWithoutRef(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;

            Console.WriteLine($"внутри SwapWithoutRef: a = {a}, b = {b}");
        }

        static void SwapWithRef(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;

            Console.WriteLine($"внутри SwapWithRef: a = {a}, b = {b}");
        }

    }
}
