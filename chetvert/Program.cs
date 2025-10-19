using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chetvert
{
 
    //ЗАДАНИЕ 4 
class Program
        {
            static bool SplitIntoWords(string text, out string firstWord, out int wordCount)
            {



                firstWord = "";
                wordCount = 0;

                if (string.IsNullOrWhiteSpace(text))
                {
                    return false;
                }

                string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                firstWord = words[0];
                wordCount = words.Length;

                return true;
            }

            static void Main(string[] args)
            {



                Console.WriteLine("Введите строку: ");
                string input = Console.ReadLine();

                string firstWord;
                int wordCount;

                bool result = SplitIntoWords(input, out firstWord, out wordCount);

                if (result == true)
                {
                    Console.WriteLine($"Первое слово: {firstWord}");
                    Console.WriteLine($"Количество слов: {wordCount}");
                }
                else
                {
                    Console.WriteLine("Ошибка: строка пуста или содержит только пробелы.");
                }
            }
        }
    }
   
