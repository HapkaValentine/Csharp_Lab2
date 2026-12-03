using System;
using System.Text;

namespace Lab2;
public class Cat
{

    public const int MaxMeowCount = 100;

    private string _name;

    public Cat(string name)
    {
        _name = ValidateName(name);
    }

    public string Name
    {
        get { return _name; }
        set { _name = ValidateName(value); }
    }

    public void Meow()
    {
        Meow(1);
    }
    public void Meow(int times)
    {
        if (times < 1 || times > MaxMeowCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(times),
                $"Количество «мяу» должно быть от 1 до {MaxMeowCount}.");
        }

        StringBuilder sound = new();

        for (int i = 0; i < times; i++)
        {
            if (i > 0)
            {
                sound.Append('-');
            }

            sound.Append("мяу");
        }

        Console.WriteLine($"{_name}: {sound}!");
    }

    public override string ToString()
    {
        return $"кот: {_name}";
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя кота не может быть пустым.", nameof(name));
        }

        return name.Trim();
    }
}