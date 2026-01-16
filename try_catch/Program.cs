using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string stop = Console.ReadLine();
            while(stop != "s")
            {
                try
                {
                    Console.WriteLine("Введите первое число: ");
                    int a = int.Parse(Console.ReadLine());
                    Console.WriteLine("Введите второе число: ");
                    int b = int.Parse(Console.ReadLine());
                    //попытка выполнить деление
                    int result = a / b;
                    Console.WriteLine($"Результат: {result}");
                }
                catch (DivideByZeroException)
                {
                    //этот блок выполнится ТОЛЬКО если произошло деление на ноль
                    Console.WriteLine("Ошибка: деление на ноль невозможно!");
                }
                catch(FormatException)
                {
                    //этоот блок выполнится ТОЛЬКО если введено не число
                    Console.WriteLine("Ошибка: нужно вводить только числа!");
                }
                catch (Exception e)
                {
                    //этот блок выполнится для ЛЮБОЙ другой ошибки
                    Console.WriteLine($"Произощла неизвестная ошибка: {e.Message}");
                }  
                Console.WriteLine("Программа продолжает работу...");
                stop = Console.ReadLine();
            }
           
        }
    }
}
