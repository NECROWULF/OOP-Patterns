using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public interface IRoutePart
{
    RouteResult Resolve(Train train);
}
