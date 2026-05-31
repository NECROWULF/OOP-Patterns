using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public interface IWay : IRoutePart
{
    Distance Distance { get; }
}
