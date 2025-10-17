using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public abstract record RouteResult
{
    private RouteResult()
    {
        Time = new Time(0);
    }

    public virtual bool IsSuccess => false;

    public Time Time { get; set; }

    public sealed record Success : RouteResult
    {
        public Success(Time time)
        {
            Time = time;
        }

        public override bool IsSuccess => true;
    }

    public sealed record NegativeSpeed : RouteResult;

    public sealed record TooLargeForce : RouteResult;

    public sealed record TooLargeSpeed : RouteResult;
}
