using Itmo.ObjectOrientedProgramming.Lab1.Measures;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routing;

public class PoweredMagneticPath : IRouteSegment
{
    private Distance Length { get; }

    private Force Force { get; }

    public PoweredMagneticPath(Distance length, Force force)
    {
        Length = length;
        Force = force;
    }

    public PassSegmentResult Process(Train train)
    {
        if (!train.ApplyForce(Force))
            return new PassSegmentResult.Failure();
        TrainTravelResult travelResult = train.Travel(Length);
        PassSegmentResult result;
        if (travelResult is TrainTravelResult.Success s)
        {
            result = new PassSegmentResult.Success(s.Time);
        }
        else
        {
            result = new PassSegmentResult.Failure();
        }

        train.ApplyForce(new Force(0));
        return result;
    }
}
