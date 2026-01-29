using Itmo.ObjectOrientedProgramming.Lab1.Measures;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routing;

public class RegularMagneticPath : IRouteSegment
{
    private readonly Distance _length;

    public RegularMagneticPath(Distance length)
    {
        _length = length;
    }

    public PassSegmentResult Process(Train train)
    {
        TrainTravelResult travelResult = train.Travel(_length);
        PassSegmentResult result;
        if (travelResult is TrainTravelResult.Success s)
        {
            result = new PassSegmentResult.Success(s.Time);
        }
        else
        {
            result = new PassSegmentResult.Failure();
        }

        return result;
    }
}
