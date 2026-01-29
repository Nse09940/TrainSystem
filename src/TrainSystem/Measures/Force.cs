namespace Itmo.ObjectOrientedProgramming.Lab1.Measures;

public class Force
{
    public double Value { get; }

    public Force(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            throw new ArgumentOutOfRangeException(nameof(value), "Значение должно быть конечным числом.");
        Value = value;
    }
}