using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2;
public class City
{
    private string _name;
    private List<Route> _routes = new();

    public City(string name)
    {
        _name = ValidateName(name);
    }

    public string Name
    {
        get { return _name; }
        set { _name = ValidateName(value); }
    }

    public IReadOnlyList<Route> Routes
    {
        get { return _routes; }
    }

    public void AddRoute(City destination, int cost)
    {
        ArgumentNullException.ThrowIfNull(destination);

        if (ReferenceEquals(destination, this))
        {
            throw new ArgumentException("Путь из города в него же не допускается.", nameof(destination));
        }

        if (HasRouteTo(destination))
        {
            throw new ArgumentException("Путь в этот город уже существует.", nameof(destination));
        }

        _routes.Add(new Route(destination, cost));
    }

    public bool HasRouteTo(City destination)
    {
        for (int i = 0; i < _routes.Count; i++)
        {
            if (ReferenceEquals(_routes[i].Destination, destination))
            {
                return true;
            }
        }

        return false;
    }

    public override string ToString()
    {
        if (_routes.Count == 0)
        {
            return $"{_name}: путей нет";
        }

        StringBuilder result = new($"{_name}: ");

        for (int i = 0; i < _routes.Count; i++)
        {
            if (i > 0)
            {
                result.Append(", ");
            }

            result.Append(_routes[i]);
        }

        return result.ToString();
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название города не может быть пустым.", nameof(name));
        }

        return name.Trim();
    }
}