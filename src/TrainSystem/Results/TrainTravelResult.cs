using Itmo.ObjectOrientedProgramming.Lab1.Measures;

namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record TrainTravelResult
{
    private TrainTravelResult() { }

    public sealed record Success(TimeStep Time) : TrainTravelResult;

    public sealed record Failure() : TrainTravelResult;
}