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
            Console.WriteLine("Подсчет слов в тексте");

            string text = "яблоко груша яблоко апельсин груша яблоко банан яблоко";
            Console.WriteLine(text);

            string[] words = text.Split(' ');

            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            foreach (var word in words) 
            {
                if (wordCount.ContainsKey(word))
                    wordCount[word]++;
                else
                    wordCount[word] = 1;
            }
            foreach (var word in wordCount) 
            {
                Console.WriteLine($"{word.Key}: {word.Value}");
            }

            string mostFider = "";
            int maxCount = 0;
            foreach (var word in wordCount) 
            {
                if (word.Value > maxCount) 
                {
                    maxCount = word.Value;
                    mostFider = word.Key;
                }

            }

            Console.WriteLine($"Самое частое слово: {mostFider}. Встречается {maxCount} раз(а)");
        }
    }
}
