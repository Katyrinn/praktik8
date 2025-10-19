using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vtoroe
{
   //   ЗАДАНИЕ 2

class Program
        {
            static bool StringLong(string text, int min)
            {
                return text.Length >= min;
            }

            static void Main(string[] args)
            {
                Console.WriteLine("Введите строку:");
                string ckok = Console.ReadLine();

                Console.WriteLine("Введите минимальную длину:");
                string dlin = Console.ReadLine();

                if (string.IsNullOrEmpty(ckok))
                {
                    Console.WriteLine("Ошибка: строка пуста или null.");
                    return;
                }

                if (int.TryParse(dlin, out int min))
                {
                    if (min > 0)
                    {
                        bool isLong = StringLong(ckok, min);

                        if (isLong)
                        {
                            Console.WriteLine($"Строка '{ckok}' достаточно длинная.");
                        }
                        else
                        {
                            Console.WriteLine($"Строка '{ckok}' слишком короткая.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: минимальная длина должна быть больше 0.");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректное число для минимальной длины.");
                }
            }
        }
    }
   
