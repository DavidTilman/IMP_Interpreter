namespace IMP_Interpreter.lib;

public interface IBooleanExpression
{
    public bool Evaluate(State s);
}


public record B_Value(bool Value) : IBooleanExpression
{
    public bool Evaluate(State _) => Value;
}

public record B_Equals(IArithmeticExpression Left, IArithmeticExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) == Right.Evaluate(s);
}

public record B_LEQ(IArithmeticExpression Left, IArithmeticExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) <= Right.Evaluate(s);
}

public record B_GEQ(IArithmeticExpression Left, IArithmeticExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) >= Right.Evaluate(s);
}

public record B_LT(IArithmeticExpression Left, IArithmeticExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) < Right.Evaluate(s);
}

public record B_NEQ(IArithmeticExpression Left, IArithmeticExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) != Right.Evaluate(s);
}

public record B_GT(IArithmeticExpression Left, IArithmeticExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) > Right.Evaluate(s);
}

public record B_Not(IBooleanExpression Expression) : IBooleanExpression
{
    public bool Evaluate(State s) => !Expression.Evaluate(s);
}

public record B_And(IBooleanExpression Left, IBooleanExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) & Right.Evaluate(s);
}

public record B_Or(IBooleanExpression Left, IBooleanExpression Right) : IBooleanExpression
{
    public bool Evaluate(State s) => Left.Evaluate(s) | Right.Evaluate(s);
}