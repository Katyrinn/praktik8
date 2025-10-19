using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktik888
{
    
        
    //ЗАДАНИЕ 1

    class Program
        {
            static double CalculatePerimeter(double dlin, double shir)
            {
                return 2 * (dlin + shir);
            }

            static void Main(string[] args)
            {
                Console.WriteLine("Введите длину прямоугольника:");
                string dl = Console.ReadLine();

                Console.WriteLine("Введите ширину прямоугольника:");
                string shr = Console.ReadLine();

                if (double.TryParse(dl, out double dlin) &&
                    double.TryParse(shr, out double shir))
                {
                    if (dlin > 0 && shir > 0)
                    {
                        double per = CalculatePerimeter(dlin, shir);
                        Console.WriteLine($"Периметр прямоугольника: {per:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: длина и ширина должны быть больше 0.");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректные числа.");
                }
            }
        }
    }
   
