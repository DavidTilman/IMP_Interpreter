using System.Dynamic;

namespace IMP_Interpreter.lib;

public record State(Dictionary<string, double> StateSpace)
{
    public double Get(string Variable)
    {
        if (!StateSpace.TryGetValue(Variable, out double _))
        {
            StateSpace.Add(Variable, 0);   
        }
        return StateSpace[Variable];
    }

    public void Set(string variable, double value)
    {
        if (StateSpace.ContainsKey(variable))
        {
            StateSpace[variable] = value; return;
        }

        StateSpace.Add(variable, value);
    }
}