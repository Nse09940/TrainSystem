namespace Itmo.ObjectOrientedProgramming.Lab1.Measures;

public class TimeStep
{
    public double Seconds { get; }

    public TimeStep(double seconds)
    {
        if (double.IsNaN(seconds) || double.IsInfinity(seconds))
            throw new ArgumentOutOfRangeException(nameof(seconds), "Значение должно быть конечным.");
        if (seconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(seconds), "Шаг времени должен быть > 0.");
        Seconds = seconds;
    }
}
