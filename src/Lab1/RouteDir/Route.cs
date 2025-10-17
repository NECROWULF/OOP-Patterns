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
        this._routeParts = routeParts.ToList();
    }

    public RouteResult Resolve(Train train)
    {
        var routeResult = new RouteResult.Success(new Time(0));
        foreach (IRoutePart routePart in _routeParts)
        {
            RouteResult currentRouteResult = routePart.Resolve(train);
            if (currentRouteResult.IsSuccess)
            {
                routeResult.Time.Value += currentRouteResult.Time.Value;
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
            return new RouteResult.TooLargeSpeed();
        }
    }
}
