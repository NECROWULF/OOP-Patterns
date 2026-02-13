using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser;

var connection = new Connection();

string arguments = Console.ReadLine() ?? throw new InvalidOperationException();

while (arguments != "exit")
{
    ExecutionResult result = Parser.Parse(arguments).Execute(connection);
    if (result is ExecutionResult.Failure failure)
    {
        Console.WriteLine("Command failed");
        Console.WriteLine(failure.Message);
    }
    else
    {
        Console.WriteLine("Command successfully executed");
    }

    arguments = Console.ReadLine() ?? throw new InvalidOperationException();
}
