using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создание словаря 
            Dictionary<string, int> people = new Dictionary<string, int>();

            //Добавление элементов
            people.Add("Марина", 47);
            people.Add("Виктор", 48);
            people["Яна"] = 39;
            Console.WriteLine("Содержимое словаря");
            foreach (var item in people) 
            {
                Console.WriteLine(item);
            }
            //Проверка наличия ключа 
            if (people.ContainsKey("Марина")) 
            {
                Console.WriteLine($"\nВозраст Марины: {people["Марина"]}");
            }

            //Обновление значения
            people["Яна"] = 41;
            Console.WriteLine($"\nОбновленный возрааст Яны: {people["Яна"]}");

            //Удаление элемента
            people.Remove("Марина");
            Console.WriteLine($"\nКоличество элементов после удаления: {people.Count()}");

            //Удаления словаря
            people.Clear();
            Console.WriteLine($"Количество элементов после очистки: {people.Count()}");

           
        }
    }
}
