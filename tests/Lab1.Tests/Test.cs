using Itmo.ObjectOrientedProgramming.Lab1.RouteDir;
using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Test
{
    public static void Scenario1()
    {
        Console.WriteLine("Scenario 1");
        var route = new RouteDir.Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
            },
            new Speed(10000));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }

    public static void Scenario2()
    {
        Console.WriteLine("Scenario 2");
        var route = new RouteDir.Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1)));
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }

    public static void Scenario3()
    {
        Console.WriteLine("Scenario 3");
        var route = new RouteDir.Route(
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
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }

    public static void Scenario4()
    {
        Console.WriteLine("Scenario 4");
        var route = new RouteDir.Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100), new Force(10)),
                new Station(new Speed(10)),
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }

    public static void Scenario5()
    {
        Console.WriteLine("Scenario 5");
        var route = new RouteDir.Route(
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
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }

    public static void Scenario6()
    {
        Console.WriteLine("Scenario 6");
        var route = new RouteDir.Route(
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
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }

    public static void Scenario7()
    {
        Console.WriteLine("Scenario 7");
        var route = new RouteDir.Route(
            new List<IRoutePart>
            {
                new Way(new Distance(100)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }

    public static void Scenario8()
    {
        Console.WriteLine("Scenario 8");
        var route = new RouteDir.Route(
            new List<IRoutePart>
            {
                new ForceWay(new Distance(100),  new Force(10)),
                new ForceWay(new Distance(100),  new Force(-20)),
            },
            new Speed(100));
        RouteResult result = route.Resolve(
            new Train(new Massa(1), new Force(1000)));
        if (result.IsSuccess)
        {
            Console.WriteLine(result.Time.Value);
        }
        else
        {
            Console.WriteLine("failure");
        }
    }
}
