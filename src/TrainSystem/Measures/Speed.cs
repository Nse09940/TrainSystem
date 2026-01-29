namespace Itmo.ObjectOrientedProgramming.Lab1.Measures;

public class Speed
{
    public double Value { get; }

    public Speed(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            throw new ArgumentOutOfRangeException(nameof(value), "Значение должно быть конечным числом.");
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Скорость не может быть отрицательной");
        Value = value;
    }
}