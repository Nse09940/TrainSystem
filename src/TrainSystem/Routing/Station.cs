using Itmo.ObjectOrientedProgramming.Lab1.Measures;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routing;

public class Station : IRouteSegment
{
    private readonly Speed _arrivalAllowedSpeed;

    private readonly TimeSpan _stationTime;

    public Station(Speed arrivalAllowedSpeed, TimeSpan stationTime)
    {
        _arrivalAllowedSpeed = arrivalAllowedSpeed;
        _stationTime = stationTime;
    }

    public PassSegmentResult Process(Train train)
    {
        if (train.Speed > _arrivalAllowedSpeed.Value)
            return new PassSegmentResult.Failure();

        return new PassSegmentResult.Success(new TimeStep(_stationTime.TotalSeconds));
    }
}