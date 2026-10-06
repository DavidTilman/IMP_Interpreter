namespace IMP_Interpreter.lib;

public interface IArithmeticExpression
{
    public double Evaluate(State s);
}



public record A_Value(double Value) : IArithmeticExpression
{
    public double Evaluate(State s) => Value;
}
public record A_Variable(string Variable) : IArithmeticExpression
{
    public double Evaluate(State s) => s.Get(Variable);
}
public record A_Plus(IArithmeticExpression Left, IArithmeticExpression Right) : IArithmeticExpression
{
    public double Evaluate(State s) => Left.Evaluate(s) + Right.Evaluate(s);
}

public record A_Sub(IArithmeticExpression Left, IArithmeticExpression Right) : IArithmeticExpression
{
    public double Evaluate(State s) => Left.Evaluate(s) - Right.Evaluate(s);
}
public record A_Mult(IArithmeticExpression Left, IArithmeticExpression Right) : IArithmeticExpression
{
    public double Evaluate(State s) => Left.Evaluate(s) * Right.Evaluate(s);
}

public record A_Neg(IArithmeticExpression Value) : IArithmeticExpression
{
    public double Evaluate(State s) => -Value.Evaluate(s);
}

public record A_Div(IArithmeticExpression Left, IArithmeticExpression Right) : IArithmeticExpression
{
    public double Evaluate(State s) => Left.Evaluate(s) / Right.Evaluate(s);
}

public record A_Mod(IArithmeticExpression Left, IArithmeticExpression Right) : IArithmeticExpression
{
    public double Evaluate(State s) => Left.Evaluate(s) % Right.Evaluate(s);
}
public record A_Pow(IArithmeticExpression Base, IArithmeticExpression Exponent) : IArithmeticExpression
{
    public double Evaluate(State s) => Math.Pow(Base.Evaluate(s), Exponent.Evaluate(s));
}
