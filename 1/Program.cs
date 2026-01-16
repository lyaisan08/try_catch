using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите целое число: ");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Вы ввели число: " + a);
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: можно вводить только целые числа!");
            }
        }
    }
}
