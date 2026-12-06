using System;

namespace LabGit
{
    class Program
    {
        static void Main(string[] args)
        {
            // ветвь 1: собственное приветствие
            Console.WriteLine("Hello from branch 1!");
            Console.WriteLine("Студент: Трепалин А. (версия студента)");
            Console.WriteLine("Напарник: Петров П.П. (строка добавлена при разрешении конфликта)");
            Console.WriteLine("Изменение напарника: Петров П.П.");

            int a = 100, b = 200;
            Console.WriteLine($"Сумма {a} + {b} = {a + b}");
        }
    }
}
