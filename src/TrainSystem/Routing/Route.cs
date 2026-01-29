using Itmo.ObjectOrientedProgramming.Lab1.Measures;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routing;

public class Route
{
    private readonly IReadOnlyCollection<IRouteSegment> _segments;

    private readonly Speed _terminalAllowedSpeed;

    public Route(IReadOnlyCollection<IRouteSegment> segments, Speed terminalAllowedSpeed)
    {
        _segments = segments;
        _terminalAllowedSpeed = terminalAllowedSpeed;
    }

    public FinallyResult Run(Train train)
    {
        double total = 0;
        foreach (IRouteSegment segment in _segments)
        {
            PassSegmentResult result = segment.Process(train);
            if (result is PassSegmentResult.Failure)
                return new FinallyResult.Failure();
            var success = (PassSegmentResult.Success)result;
            total += success.Time.Seconds;
        }

        if (train.Speed > _terminalAllowedSpeed.Value)
            return new FinallyResult.Failure();

        return new FinallyResult.Success(new TimeStep(total));
    }
}