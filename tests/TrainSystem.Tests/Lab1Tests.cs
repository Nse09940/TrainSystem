using Itmo.ObjectOrientedProgramming.Lab1.Measures;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.Routing;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Lab1Tests
{
    [Fact]
    public void RunRoute_ShouldSucceed_When_PoweredPathAcceleratesToRouteLimit()
    {
        // Arrange
        Train train = CreateTrain();
        double routeLimit = 10;

        var route = new Route(
            new IRouteSegment[]
            {
                Pow(1, routeLimit),
                Reg(1),
            },
            new Speed(routeLimit));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        FinallyResult.Success success2 = Assert.IsAssignableFrom<FinallyResult.Success>(result);
        Assert.InRange(TimeSpan.FromSeconds(success2.TotalTime.Seconds), TimeSpan.FromTicks(1), TimeSpan.MaxValue);
    }

    [Fact]
    public void RunRoute_ShouldFail_When_PoweredPathAcceleratesBeyondRouteLimit()
    {
        // Arrange
        Train train = CreateTrain();
        double routeLimit = 9;

        var route = new Route(
            new IRouteSegment[]
            {
                Pow(1, 10),
                Reg(1),
            },
            new Speed(routeLimit));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        Assert.IsAssignableFrom<FinallyResult.Failure>(result);
    }

    [Fact]
    public void RunRoute_ShouldSucceed_When_SpeedWithinStationAndRouteLimits()
    {
        // Arrange
        Train train = CreateTrain();
        double routeLimit = 10;
        double stationLimit = 10;

        var route = new Route(
            new IRouteSegment[]
            {
                Pow(1, 10),
                Reg(1),
                StationWithLimit(stationLimit),
                Reg(1),
            },
            new Speed(routeLimit));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        FinallyResult.Success success = Assert.IsType<FinallyResult.Success>(result);
        Assert.InRange(TimeSpan.FromSeconds(success.TotalTime.Seconds), TimeSpan.FromTicks(1), TimeSpan.MaxValue);
    }

    [Fact]
    public void RunRoute_ShouldFail_When_ArrivalSpeedExceedsStationLimit()
    {
        // Arrange
        Train train = CreateTrain();
        double stationLimit = 8;

        var route = new Route(
            new IRouteSegment[]
            {
                Pow(1, 9),
                StationWithLimit(stationLimit),
                Reg(1),
            },
            new Speed(100));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        Assert.IsAssignableFrom<FinallyResult.Failure>(result);
    }

    [Fact]
    public void RunRoute_ShouldFail_When_FinalSpeedExceedsRouteLimitDespiteStationAllowance()
    {
        // Arrange
        Train train = CreateTrain();
        double routeLimit = 9;
        double stationLimit = 15;

        var route = new Route(
            new IRouteSegment[]
            {
                Pow(1, 10),
                Reg(1),
                StationWithLimit(stationLimit),
                Reg(1),
            },
            new Speed(routeLimit));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        Assert.IsAssignableFrom<FinallyResult.Failure>(result);
    }

    [Fact]
    public void RunRoute_ShouldSucceed_When_SpeedIsAdjustedForStationAndRouteLimits()
    {
        // Arrange
        Train train = CreateTrain();
        double stationLimit = 8;
        double routeLimit = 10;

        var route = new Route(
            new IRouteSegment[]
            {
                Pow(1, 9),
                Reg(1),
                Pow(1, -1),
                StationWithLimit(stationLimit),
                Reg(1),
                Pow(1, 5),
                Reg(1),
                Pow(1, -3),
            },
            new Speed(routeLimit));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        FinallyResult.Success success = Assert.IsType<FinallyResult.Success>(result);
        Assert.InRange(TimeSpan.FromSeconds(success.TotalTime.Seconds), TimeSpan.FromTicks(1), TimeSpan.MaxValue);
    }

    [Fact]
    public void RunRoute_ShouldFail_When_OnlyRegularPathAndNoAcceleration()
    {
        // Arrange
        Train train = CreateTrain();

        var route = new Route(
            new IRouteSegment[]
            {
                Reg(1),
            },
            new Speed(100));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        Assert.IsAssignableFrom<FinallyResult.Failure>(result);
    }

    [Fact]
    public void RunRoute_ShouldFail_When_OppositeForcesCauseInvalidMotion()
    {
        // Arrange
        Train train = CreateTrain();
        double x = 1;
        double y = 1;

        var route = new Route(
            new IRouteSegment[]
            {
                Pow(x, y),
                Pow(x, -2 * y),
            },
            new Speed(100));

        // Act
        FinallyResult result = route.Run(train);

        // Assert
        Assert.IsAssignableFrom<FinallyResult.Failure>(result);
    }

    private static Train CreateTrain(double mass = 1, double maxForce = 100, double dtSeconds = 1)
    {
        return new Train(new Mass(mass), new Force(maxForce), new TimeStep(dtSeconds));
    }

    private static RegularMagneticPath Reg(double length)
    {
        return new RegularMagneticPath(new Distance(length));
    }

    private static PoweredMagneticPath Pow(double length, double force)
    {
        return new PoweredMagneticPath(new Distance(length), new Force(force));
    }

    private static Station StationWithLimit(double allowedSpeed, int stationTime = 5)
    {
        return new Station(
            new Speed(allowedSpeed),
            TimeSpan.FromSeconds(stationTime));
    }
}