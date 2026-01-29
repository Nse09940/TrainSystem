using Itmo.ObjectOrientedProgramming.Lab1.Measures;

namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record PassSegmentResult
{
    private PassSegmentResult() { }

    public sealed record Success(TimeStep Time) : PassSegmentResult;

    public sealed record Failure() : PassSegmentResult;
}