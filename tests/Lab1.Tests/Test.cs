using Itmo.ObjectOrientedProgramming.Lab1.RouteDir;
using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Test
{
    [Fact]
    public static void Test1()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
            },
            new Speed(10000));

        // act
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));

        // assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public static void Test2()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));

        // act
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1)));

        // assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public static void Test3()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
                new Station(new Speed(100)),
                new Way(new Distance(100)),
            },
            new Speed(100));

        // act
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));

        // assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public static void Test4()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Station(new Speed(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));

        // act
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));

        // assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public static void Test5()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
                new Station(new Speed(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));

        // act
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));

        // assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public static void Test6()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(1000)),
                new Way(new Distance(100)),
                new ForceWay(new Distance(100), new Force(-900)),
                new Station(new Speed(100)),
                new Way(new Distance(100)),
                new ForceWay(new Distance(100), new Force(1000)),
                new Way(new Distance(100)),
                new ForceWay(new Distance(100), new Force(-1000)),
            },
            new Speed(100));

        // act
        var train = new Train(new Massa(1), new Force(10000));
        RouteResult result = route.Resolve(train);

        // assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public static void Test7()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new Way(new Distance(100)),
            },
            new Speed(100));
        var train = new Train(new Massa(1), new Force(1000));

        // act
        RouteResult result = route.Resolve(train);

        // assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public static void Test8()
    {
        // arrange
        var route = new Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100),  new Force(10)),
                new ForceWay(new Distance(100),  new Force(-20)),
            },
            new Speed(100));

        // act
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));

        // assert
        Assert.IsType<RouteResult.Failure>(result);
    }
}
