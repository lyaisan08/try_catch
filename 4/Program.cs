using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 56, 90, 56, 3 };
            Console.WriteLine("Массив: ");
            for(int i  = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i] + " ");
            }
            try
            {
                Console.WriteLine("Массив содержит 5 элементов (индексы 0-4)");
                Console.WriteLine("Введите индекс элемента для отображения: ");
                int ind = int.Parse(Console.ReadLine());
                if(ind < 0)
                {
                    throw new Exception("Ошибка: индекс не может быть отрицательным!");
                }
                Console.WriteLine($"Элемент с индексом {ind} - {numbers[ind]}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: введент неверный индекс!");
                Console.WriteLine("Введите индекс от 0 до 4");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: нужно вводить только числа!");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
