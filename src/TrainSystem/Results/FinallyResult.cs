using Itmo.ObjectOrientedProgramming.Lab1.Measures;

namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record FinallyResult
{
    private FinallyResult() { }

    public sealed record Success(TimeStep TotalTime) : FinallyResult;

    public sealed record Failure() : FinallyResult;
}