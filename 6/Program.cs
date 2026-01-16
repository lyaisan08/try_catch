using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[5];
            Console.WriteLine("Заполните массив из 5 элементов: ");
            for(int i = 0; i < numbers.Length; i++)
            {
                bool a = false;
                while(a == false)
                {
                    try
                    {
                        Console.WriteLine($"Введите {i + 1} элемент");
                        numbers[i] = int.Parse(Console.ReadLine());
                        a = true;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка: нужно вводить только целые числа!");
                    }
                    catch(Exception e)
                    {
                        Console.WriteLine($"Ошибка: {e.Message}");
                    }
                }
            }
            Console.WriteLine("Массив: ");
            for(int i = 0;i < numbers.Length;i++)
            {
                Console.WriteLine($"Элемент {i + 1} = {numbers[i]}");
            }
        }
    }
}
