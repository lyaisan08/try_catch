using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите первое число: ");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Введите второе число: ");
                int b = int.Parse(Console.ReadLine());
                int result = a / b;
                Console.WriteLine($"Результат деления: {result}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Ошибка: деление на ноль невозможно!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: нужно вводить только числа!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Произошла неизвестная ошибка: {e.Message}");
            }
        }
    }
}
