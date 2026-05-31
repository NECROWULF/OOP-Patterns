using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public class Route
{
    private readonly List<IRoutePart> _routeParts;

    public Speed MaxSpeed { get; private set; }

    public Route(IEnumerable<IRoutePart> routeParts, Speed maxSpeed)
    {
        MaxSpeed = maxSpeed;
        _routeParts = routeParts.ToList();
    }

    public RouteResult Resolve(Train train)
    {
        var routeResult = new RouteResult.Success(new Time(TimeSpan.Zero));
        foreach (IRoutePart routePart in _routeParts)
        {
            RouteResult currentRouteResult = routePart.Resolve(train);
            if (currentRouteResult is RouteResult.Success success)
            {
                routeResult = new RouteResult.Success(
                    routeResult.SpentTime + success.SpentTime);
            }
            else
            {
                return currentRouteResult;
            }
        }

        if (train.Speed.Value <= MaxSpeed.Value)
        {
            return routeResult;
        }
        else
        {
            return new RouteResult.Failure(new FinalSpeedResult.Failure("too much speed"));
        }
    }
}
