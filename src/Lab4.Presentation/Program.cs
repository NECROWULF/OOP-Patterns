using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser;

var connection = new Connection();

string arguments = Console.ReadLine() ?? throw new InvalidOperationException();

var parser = Parser.CreateBasicParser();

while (arguments != "exit")
{
    ExecutionResult result = parser.Parse(arguments).Execute(connection);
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
