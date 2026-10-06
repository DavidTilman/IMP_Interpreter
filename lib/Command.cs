using System.Linq.Expressions;
using System.Runtime.Intrinsics.X86;

namespace IMP_Interpreter.lib;

public interface ICommand
{
    public void Execute(State state);
}

public record C_Skip() : ICommand
{
    public void Execute(State _) {}
}

public record C_Assign(string Variable, IArithmeticExpression AExp) : ICommand
{
    public void Execute(State s) => s.Set(Variable, AExp.Evaluate(s)); 
}

public record C_Sequence(ICommand First, ICommand Second) : ICommand
{
    public void Execute(State s)
    {
        First.Execute(s);
        Second.Execute(s);
    }
}

public record C_If(IBooleanExpression Condition, ICommand OnTrue, ICommand OnFalse) : ICommand
{
    public void Execute(State s) => (Condition.Evaluate(s) ? OnTrue : OnFalse).Execute(s);
}

public record C_While(IBooleanExpression Condition, ICommand LoopBody) : ICommand
{
    public void Execute(State s)
    {
        while (Condition.Evaluate(s))
        {
            LoopBody.Execute(s);
        }
    }
}

public record C_Print_AExp(IArithmeticExpression AExp) : ICommand
{
    public void Execute(State s)
    {
        Console.WriteLine(AExp.Evaluate(s));
    }
}

public record C_Print_Var(string variable) : ICommand 
{
    public void Execute(State s)
    {
        Console.WriteLine(s.Get(variable));
    }
}

public record C_Print_BExp(IBooleanExpression BExp) : ICommand
{
    public void Execute(State s)
    {
        Console.WriteLine(BExp.Evaluate(s));
    }
}

public record C_Read(string Variable) : ICommand
{
    public void Execute(State s)
    {
        s.Set(Variable, double.Parse(Console.ReadLine()!));
    }
}

public record C_Repeat(IBooleanExpression Until, ICommand Command) : ICommand
{
    public void Execute(State s)
    {
        while (!Until.Evaluate(s))
        {
            Command.Execute(s);   
        }
    }
}