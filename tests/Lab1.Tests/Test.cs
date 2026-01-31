using Itmo.ObjectOrientedProgramming.Lab1.RouteDir;
using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Test
{
    [Fact]
    public static void Scenario1()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
            },
            new Speed(10000));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
    }

    [Fact]
    public static void Scenario2()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1)));
    }

    [Fact]
    public static void Scenario3()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
                new Station(new Speed(100)),
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
    }

    [Fact]
    public static void Scenario4()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Station(new Speed(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
    }

    [Fact]
    public static void Scenario5()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
                new Station(new Speed(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
    }

    [Fact]
    public static void Scenario6()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(100)),
                new Way(new Distance(100)),
                new ForceWay(new Distance(100), new Force(-10)),
                new Station(new Speed(100)),
                new Way(new Distance(100)),
                new ForceWay(new Distance(100), new Force(100)),
                new Way(new Distance(100)),
                new ForceWay(new Distance(100), new Force(-80)),
            },
            new Speed(100));
        var train = new Train(new Massa(1), new Force(1000));
        RouteResult result = route.Resolve(train);
    }

    [Fact]
    public static void Scenario7()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
    }

    [Fact]
    public static void Scenario8()
    {
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100),  new Force(10)),
                new ForceWay(new Distance(100),  new Force(-20)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
    }
}
