using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tretii
{


    //ЗАДАНИЕ 3
    internal class Program
    {
      
            static void IncreaseNumber(ref int number, int increment)
            {
                number += increment;
            }

            static void Main(string[] args)
            {
                Console.WriteLine("Введите число:");
                string chto = Console.ReadLine();

                Console.WriteLine("Введите величину увеличения:");
                string naskok = Console.ReadLine();

                if (int.TryParse(chto, out int number))
                {
                    if (int.TryParse(naskok, out int increment))
                    {
                        if (increment >= 0)
                        {
                            Console.WriteLine($"До увеличения: {number}");
                            IncreaseNumber(ref number, increment);
                            Console.WriteLine($"После увеличения: {number}");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: величина увеличения должна быть неотрицательной.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: введите корректное число для величины увеличения.");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректное число.");
                }
            }
        }
    }
   