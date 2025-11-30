using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public interface IModificatorFactory<TModificator>
{
    IUnit Create(IUnit unit);
}
