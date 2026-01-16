using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите размер массива: ");
                int a = int.Parse(Console.ReadLine());
                if (a <= 0)
                {
                    throw new Exception("Ошибка: размер массива должен быть положительным!");
                }
                double[] numbers1 = new double[a];
                double[] numbers2 = new double[a];
                double[] numbers3 = new double[a];  
                Console.WriteLine("Введите элементы первого массива: ");
                for (int i = 0; i < numbers1.Length; i++)
                {
                    numbers1[i] = double.Parse(Console.ReadLine());

                }
                Console.WriteLine("Введите элементы второго массива: ");
                for (int i = 0; i < numbers2.Length; i++)
                {
                    numbers2[i] = double.Parse(Console.ReadLine());
                    if (numbers2[i] == 0)
                    {
                        throw new DivideByZeroException();
                    }
                }
                Console.WriteLine("Результат деления первого массива на второй (3 массив): ");
                for (int i = 0; i < numbers3.Length; i++)
                {            
                    numbers3[i] = numbers1[i] / numbers2[i];
                    Console.WriteLine($"элемент {i + 1} = " + numbers3[i]);
                }
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Ошибка: деление на ноль запрещено!");
            }
            catch (FormatException)
            {
                Console.WriteLine($"Ошибка: нужно вводить только числа!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}
