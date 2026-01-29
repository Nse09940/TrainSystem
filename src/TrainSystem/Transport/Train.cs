using Itmo.ObjectOrientedProgramming.Lab1.Measures;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Transport;

public class Train
{
    private readonly Mass _mass;
    private readonly Force _maxForce;
    private readonly TimeStep _deltaTime;
    private Force _currentForce;

    public Train(Mass mass, Force maxForce, TimeStep timeStep)
    {
        _mass = new Mass(mass.Value);
        _maxForce = new Force(maxForce.Value);
        _deltaTime = timeStep;
        Speed = 0.0;
        AccelerationTrain = new Acceleration(0);
        _currentForce = new Force(0);
    }

    public double Speed { get; private set; }

    public Acceleration AccelerationTrain { get; private set; }

    public bool ApplyForce(Force force)
    {
        var forces = new Force(force.Value);
        if (force.Value < -_maxForce.Value || force.Value > _maxForce.Value)
            return false;

        _currentForce = forces;
        double acceleration = _currentForce.Value / _mass.Value;
        AccelerationTrain = new Acceleration(acceleration);
        return true;
    }

    public TrainTravelResult Travel(Distance distance)
    {
        double remaining = distance.Value;
        double speed = Speed;

        double acceleration = AccelerationTrain.Value;
        double deltaTime = _deltaTime.Seconds;
        if (remaining <= 0)
            return new TrainTravelResult.Failure();
        double time = 0;
        while (remaining > 0)
        {
            double speedNext = speed + (acceleration * deltaTime);
            if (speedNext <= 0)
                return new TrainTravelResult.Failure();
            double deltaDistance = speedNext * deltaTime;
            remaining -= deltaDistance;
            time += deltaTime;
            speed = speedNext;
        }

        Speed = speed;
        return new TrainTravelResult.Success(new TimeStep(time));
    }
}