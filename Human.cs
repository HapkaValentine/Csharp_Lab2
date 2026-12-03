using _2laba;
using System;

namespace Lab2;
public class Human
{

    public const int MinHeight = 30;

    public const int MaxHeight = 300;

    private Name _name;
    private int _height;
    private Human? _father;

    public Human(string name, int height)
        : this(new Name(name), height, null)
    {
    }

    public Human(string name, int height, Human father)
        : this(new Name(name), height, father)
    {
    }

    public Human(Name name, int height)
        : this(name, height, null)
    {
    }

    public Human(Name name, int height, Human? father)
    {
        _name = ValidateName(name);
        _height = ValidateHeight(height);
        Father = father;
    }

    public Name Name
    {
        get { return _name; }
        set
        {
            _name = ValidateName(value);
            InheritFromFather();
        }
    }

    public int Height
    {
        get { return _height; }
        set { _height = ValidateHeight(value); }
    }

    public Human? Father
    {
        get { return _father; }
        set
        {
            if (ReferenceEquals(value, this))
            {
                throw new ArgumentException("Человек не может быть собственным отцом.", nameof(value));
            }

            _father = value;
            InheritFromFather();
        }
    }

    public override string ToString()
    {
        return $"{_name}, {_height}";
    }

    private static Name ValidateName(Name name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return name;
    }

    private static int ValidateHeight(int height)
    {
        if (height < MinHeight || height > MaxHeight)
        {
            throw new ArgumentOutOfRangeException(
                nameof(height),
                $"Рост должен быть от {MinHeight} до {MaxHeight}.");
        }

        return height;
    }
    private void InheritFromFather()
    {
        if (_father == null)
        {
            return;
        }

        Name fatherName = _father.Name;

        if (_name.LastName == null && fatherName.LastName != null)
        {
            _name.LastName = fatherName.LastName;
        }

        if (_name.MiddleName == null && fatherName.FirstName != null)
        {
            _name.MiddleName = CreateMiddleName(fatherName.FirstName);
        }
    }

    private static string CreateMiddleName(string fatherFirstName)
    {
        if (string.Equals(fatherFirstName, "Лев", StringComparison.OrdinalIgnoreCase))
        {
            return "Львович";
        }

        char lastLetter = fatherFirstName[fatherFirstName.Length - 1];
        string withoutLastLetter = fatherFirstName.Substring(0, fatherFirstName.Length - 1);

        if (lastLetter == 'й' || lastLetter == 'ь')
        {
            return withoutLastLetter + "евич";
        }

        if (lastLetter == 'а' || lastLetter == 'я')
        {
            return withoutLastLetter + "ич";
        }

        return fatherFirstName + "ович";
    }
}