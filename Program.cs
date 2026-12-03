using _2laba;
using System;
using System.Text;

namespace Lab2;

public class Program
{
    private const int MaxTextLength = 30;

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool isRunning = true;

        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Выберите пункт", 0, 7);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    RunNames();
                    break;
                case 2:
                    RunHumanWithName();
                    break;
                case 3:
                    RunHumanWithFather();
                    break;
                case 4:
                    RunCities();
                    break;
                case 5:
                    RunCreateNames();
                    break;
                case 6:
                    RunCreateHumans();
                    break;
                case 7:
                    RunCat();
                    break;
                default:
                    isRunning = false;
                    Console.WriteLine("Работа завершена.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== Лабораторная работа №2 =====");
        Console.WriteLine("1. Задание 1.3 - Имена");
        Console.WriteLine("2. Задание 2.2 - Человек с именем");
        Console.WriteLine("3. Задание 2.3 - Человек с родителем");
        Console.WriteLine("4. Задание 3.3 - Города");
        Console.WriteLine("5. Задание 4.5 - Создаем Имена");
        Console.WriteLine("6. Задание 4.6 - Создаем Человека");
        Console.WriteLine("7. Задание 5.2 - Кот мяукает");
        Console.WriteLine("0. Выход");
    }

    private static void RunNames()
    {
        Console.WriteLine("--- Задание 1.3. Имена ---");

        Name cleopatra = new("Клеопатра");
        Name pushkin = new("Александр", "Пушкин", "Сергеевич");
        Name mayakovsky = new("Владимир", "Маяковский");

        Console.WriteLine(cleopatra);
        Console.WriteLine(pushkin);
        Console.WriteLine(mayakovsky);

        Console.WriteLine();

        if (!ReadYesNo("Создать своё имя?"))
        {
            return;
        }

        while (true)
        {
            string lastName = ReadText("Фамилия", true);
            string firstName = ReadText("Личное имя", true);
            string middleName = ReadText("Отчество", true);

            Name name = new(firstName, lastName, middleName);

            if (name.ToString().Length == 0)
            {
                Console.WriteLine("Ошибка: нужно задать хотя бы одну часть имени.");
                continue;
            }

            Console.WriteLine($"Результат: {name}");
            return;
        }
    }

    private static void RunHumanWithName()
    {
        Console.WriteLine("--- Задание 2.2. Человек с именем ---");

        Human cleopatra = new(new Name("Клеопатра"), 152);
        Human pushkin = new(new Name("Александр", "Пушкин", "Сергеевич"), 167);
        Human mayakovsky = new(new Name("Владимир", "Маяковский"), 189);

        Console.WriteLine(cleopatra);
        Console.WriteLine(pushkin);
        Console.WriteLine(mayakovsky);
    }

    private static void RunHumanWithFather()
    {
        Console.WriteLine("--- Задание 2.3. Человек с родителем ---");

        Human ivan = new(new Name("Иван", "Чудов"), 180);
        Human petr = new(new Name("Петр", "Чудов"), 175);
        Human boris = new(new Name("Борис"), 170);

        Console.WriteLine("До назначения отцов:");
        Console.WriteLine(ivan);
        Console.WriteLine(petr);
        Console.WriteLine(boris);

        petr.Father = ivan;
        boris.Father = petr;

        Console.WriteLine();
        Console.WriteLine("После назначения отцов (Иван - отец Петра, Петр - отец Бориса):");
        Console.WriteLine(ivan);
        Console.WriteLine(petr);
        Console.WriteLine(boris);
    }

    private static void RunCities()
    {
        Console.WriteLine("--- Задание 3.3. Города ---");

        City a = new("A");
        City b = new("B");
        City c = new("C");
        City d = new("D");
        City e = new("E");
        City f = new("F");

        a.AddRoute(b, 5);
        a.AddRoute(d, 6);
        a.AddRoute(f, 1);

        b.AddRoute(a, 5);
        b.AddRoute(c, 3);

        c.AddRoute(b, 3);
        c.AddRoute(d, 4);

        d.AddRoute(a, 6);
        d.AddRoute(c, 4);
        d.AddRoute(e, 2);

        e.AddRoute(f, 2);

        f.AddRoute(b, 1);
        f.AddRoute(e, 2);

        City[] cities = { a, b, c, d, e, f };

        for (int i = 0; i < cities.Length; i++)
        {
            Console.WriteLine(cities[i]);
        }

        Console.WriteLine();

        while (ReadYesNo("Добавить новый путь?"))
        {
            for (int i = 0; i < cities.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {cities[i].Name}");
            }

            int from = ReadInt("Откуда (номер города)", 1, cities.Length) - 1;
            int to = ReadInt("Куда (номер города)", 1, cities.Length) - 1;
            int cost = ReadInt("Стоимость", Route.MinCost, Route.MaxCost);

            if (from == to)
            {
                Console.WriteLine("Ошибка: путь из города в него же не допускается.");
            }
            else if (cities[from].HasRouteTo(cities[to]))
            {
                Console.WriteLine("Ошибка: такой путь уже существует.");
            }
            else
            {
                cities[from].AddRoute(cities[to], cost);
                Console.WriteLine($"Путь добавлен: {cities[from]}");
            }
        }
    }

    private static void RunCreateNames()
    {
        Console.WriteLine("--- Задание 4.5. Создаем Имена ---");

        Name cleopatra = new("Клеопатра");
        Name pushkin = new("Александр", "Пушкин", "Сергеевич");
        Name mayakovsky = new("Владимир", "Маяковский");
        Name christopher = new("Христофор", "Бонифатьевич");

        Console.WriteLine($"1. {cleopatra}");
        Console.WriteLine($"2. {pushkin}");
        Console.WriteLine($"3. {mayakovsky}");
        Console.WriteLine($"4. {christopher}");
    }

    private static void RunCreateHumans()
    {
        Console.WriteLine("--- Задание 4.6. Создаем Человека ---");

        Human lev = new("Лев", 170);
        Human sergey = new(new Name("Сергей", "Пушкин"), 168, lev);
        Human alexander = new("Александр", 167, sergey);

        Console.WriteLine($"1. {lev}");
        Console.WriteLine($"2. {sergey}");
        Console.WriteLine($"3. {alexander}");

        Console.WriteLine();

        if (!ReadYesNo("Создать своего человека?"))
        {
            return;
        }

        Human[] possibleFathers = { lev, sergey, alexander };

        string firstName = ReadText("Личное имя", false);
        int height = ReadInt("Рост, см", Human.MinHeight, Human.MaxHeight);
        Human person;

        if (ReadYesNo("Указать отца?"))
        {
            for (int i = 0; i < possibleFathers.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {possibleFathers[i]}");
            }

            int number = ReadInt("Номер отца", 1, possibleFathers.Length);
            person = new Human(firstName, height, possibleFathers[number - 1]);
        }
        else
        {
            person = new Human(firstName, height);
        }

        Console.WriteLine($"Результат: {person}");
    }

    private static void RunCat()
    {
        Console.WriteLine("--- Задание 5.2. Кот мяукает ---");

        Cat barsik = new("Барсик");

        Console.WriteLine(barsik);
        barsik.Meow();
        barsik.Meow(3);

        Console.WriteLine();

        if (!ReadYesNo("Создать своего кота?"))
        {
            return;
        }

        Cat cat = new(ReadText("Введите имя кота", false));
        Console.WriteLine(cat);
        cat.Meow();

        int times = ReadInt("Сколько раз мяукнуть", 1, Cat.MaxMeowCount);
        cat.Meow(times);
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");
            string? line = Console.ReadLine();

            if (int.TryParse(line, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }
    private static string ReadText(string prompt, bool isOptional)
    {
        while (true)
        {
            if (isOptional)
            {
                Console.Write($"{prompt} (Enter - пропустить): ");
            }
            else
            {
                Console.Write($"{prompt}: ");
            }

            string line = (Console.ReadLine() ?? string.Empty).Trim();

            if (line.Length == 0 && isOptional)
            {
                return line;
            }

            if (line.Length > 0 && line.Length <= MaxTextLength && IsNameText(line))
            {
                return line;
            }

            Console.WriteLine($"Ошибка: только буквы, пробел и дефис, от 1 до {MaxTextLength} символов.");
        }
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (да/нет): ");
            string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (answer == "да" || answer == "д")
            {
                return true;
            }

            if (answer == "нет" || answer == "н")
            {
                return false;
            }

            Console.WriteLine("Ошибка: введите «да» или «нет».");
        }
    }

    private static bool IsNameText(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            char symbol = text[i];

            if (!char.IsLetter(symbol) && symbol != '-' && symbol != ' ')
            {
                return false;
            }
        }

        return true;
    }
}