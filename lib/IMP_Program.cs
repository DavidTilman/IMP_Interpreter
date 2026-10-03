namespace IMP_Interpreter.lib;

public record IMP_Program(ICommand Program, State Input)
{
    public void Execute() => Program.Execute(Input);
}