namespace Itmo.ObjectOrientedProgramming.Lab1.Measures;

public class Distance
{
    public double Value { get; }

    public Distance(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            throw new ArgumentOutOfRangeException(nameof(value), "Значение должно быть конечным числом.");
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Расстояние не может быть отрицательным");
        Value = value;
    }
}
