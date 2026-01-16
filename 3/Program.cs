using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите размер массива: ");
                int a = int.Parse(Console.ReadLine());
                if(a <= 0)
                {
                    throw new Exception("Ошибка: размер массива должен быть положительным!"); 
                }
                int[] numbers = new int[a];
                for(int i  = 0; i < numbers.Length; i++)
                {
                    Console.WriteLine($"Введите элемент {i + 1}: ");
                    numbers[i] = int.Parse(Console.ReadLine());
                }
                Console.WriteLine("Массив: ");
                for(int i = 0;i < numbers.Length; i++)
                {
                    Console.WriteLine($"элемент {i + 1} = " + numbers[i]);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine($"Ошибка: нужно вводить только целые числа!");
            }
            catch (Exception e) 
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}
