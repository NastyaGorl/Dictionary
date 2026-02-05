using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika_Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> dic = new Dictionary<int, string>();
            dic.Add(5, "Отлично");
            dic.Add(4, "Хорошо");
            dic.Add(3, "Удовлетворительно");
            dic.Add(2, "Неудовлетворительно");
            Console.WriteLine("Создали словарь с 4 оценками");

            Console.Write("Введите оценки через пробел: ");
            string input = Console.ReadLine();
            string[] grades = input.Split(' ');
            Console.WriteLine($"Результаты перевода");

            foreach (string gradeStr in grades)
            {
                if (int.TryParse(gradeStr, out int grade))
                {
                    if (dic.TryGetValue(grade, out string gradeString))
                    {
                        Console.WriteLine($"{grade} -> {gradeString}");
                    }
                    else
                    {
                        Console.WriteLine($"{grade} -> нет такой оценки");
                    }
                }
                else
                {
                    Console.WriteLine($"'{gradeStr}' -> не является числом");
                }
            }
            Console.WriteLine($"Весь словарь оценок");
            if (dic.Count == 0)
            {
                Console.WriteLine("Словарь пуст");
            }
            else 
            {
                int koll = 1;
                foreach (var item in dic) 
                {
                    Console.WriteLine($"{koll}. {item.Key} -> {item.Value}");
                    koll++;
                }
            }

            //Доп задания
            // 1 задание
            Console.WriteLine("Хотите добавить новую оценку");
            string val = Console.ReadLine();
            if (val.ToLower() == "да") 
            {
                Console.Write("Введите числовую оценку: ");
                string newGradeStr = Console.ReadLine();

                if (int.TryParse(newGradeStr, out int newGrade))
                {
                    if (dic.ContainsKey(newGrade))
                    {
                        Console.WriteLine($"Оценка {newGrade} уже существует в словаре");
                    }
                    else
                    {
                        Console.Write("Введите текствовое описание: ");
                        string sal = Console.ReadLine();

                        dic.Add(newGrade, sal);
                        Console.WriteLine($"Оценка {newGrade} -> \"{sal}\" добавлена в словарь");
                    }
                }
                else 
                {
                    Console.WriteLine("Некорректный ввод числовой оценки");
                }
            }

            // 2 задание 
            Console.WriteLine("\n=== Статистика оценок ===");
            Dictionary<string, int> stats = new Dictionary<string, int>();
            stats["отлично"] = 0;
            stats["хорошо"] = 0;
            stats["удовлетворительно"] = 0;
            stats["неудовлетворительно"] = 0;
            stats["неизвестно"] = 0;

            int sum = 0;
            int count = 0;

            foreach (string gradeStr in grades)
            {
                if (int.TryParse(gradeStr, out int grade))
                {
                    if (dic.TryGetValue(grade, out string description))
                    {
                        if (stats.ContainsKey(description))
                        {
                            stats[description]++;
                        }
                        else
                        {
                            stats[description] = 1;
                        }
                        if (grade >= 2 && grade <= 5)
                        {
                            sum += grade;
                            count++;
                        }
                    }
                    else
                    {
                        stats["неизвестно"]++;
                    }
                }
                else
                {
                    stats["неизвестно"]++;
                }
            }
            foreach (var item in stats)
            {
                if (item.Value > 0)
                {
                    Console.WriteLine($"{item.Key}: {item.Value}");
                }
            }

            if (count > 0)
            {
                double average = (double)sum / count;
                Console.WriteLine($"Средний балл: {average:F2}");
            }

            //3 задание
            Console.Write("\nВведите текстовую оценку для обратного перевода: ");
            string textGrade = Console.ReadLine();
            int foundGrade = 0;
            bool found = false;
            foreach (var item in dic)
            {
                if (item.Value == textGrade)
                {
                    foundGrade = item.Key;
                    found = true;
                    break;
                }
            }
            if (found)
            {
                Console.WriteLine($"Числовая оценка: {foundGrade}");
            }
            else
            {
                Console.WriteLine("Такая текстовая оценка не найдена");
            }

        }
    }
}
