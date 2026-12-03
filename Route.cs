using _2laba;
using System;

namespace Lab2;

public class Route
{
    public const int MinCost = 1;
    public const int MaxCost = 1000;

    private City _destination;
    private int _cost;
    public Route(City destination, int cost)
    {
        ArgumentNullException.ThrowIfNull(destination);

        _destination = destination;
        _cost = ValidateCost(cost);
    }
    public City Destination
    {
        get { return _destination; }
    }
    public int Cost
    {
        get { return _cost; }
        set { _cost = ValidateCost(value); }
    }
    public override string ToString()
    {
        return $"{_destination.Name}:{_cost}";
    }

    private static int ValidateCost(int cost)
    {
        if (cost < MinCost || cost > MaxCost)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cost),
                $"Стоимость должна быть от {MinCost} до {MaxCost}.");
        }

        return cost;
    }
}