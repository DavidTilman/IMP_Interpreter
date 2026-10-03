/*
Command    := Simple (";" Simple)*
Simple     := "skip"
            | VAR ":=" AExp
            | "print" (BExp | AExp)
            | "if" BExp "then" Simple "else" Simple
            | "while" BExp "do" Simple
            | "(" Command ")"

AExp       := Term (("+" | "-") Term)*
Term       := Factor ("*" Factor)*
Factor     := NUM | VAR | "(" AExp ")"

BExp       := BTerm ("|" BTerm)*
BTerm      := BFactor ("&" BFactor)*
BFactor    := "true" | "false"
            | "¬" BFactor
            | "(" BExp ")"
            | AExp "=" AExp
            | AExp "<=" AExp
*/

using System.Globalization;

namespace IMP_Interpreter.lib;

public class ParseException(string message) : Exception(message);

public class Parser(List<Token> tokens)
{
    private int pos = 0;

    Token Peek() => tokens[pos];          // look at the current token
    Token Advance() => tokens[pos++];     // consume it and move on
    bool Check(TokenType t) => Peek().Type == t;

    Token Expect(TokenType t)
    {
        if (!Check(t))
            throw new ParseException($"Expected {t} but found '{Peek().Text}' (token {pos})");
        return Advance();
    }

    public ICommand ParseProgram()
    {
        var command = ParseCommand();
        Expect(TokenType.EOF);
        return command;
    }

    // ---------- commands ----------

    ICommand ParseCommand()
    {
        var left = ParseSimple();
        while (Check(TokenType.SemiColon))
        {
            Advance();
            left = new C_Sequence(left, ParseSimple());
        }
        return left;
    }

    ICommand ParseSimple()
    {
        switch (Peek().Type)
        {
            case TokenType.Skip:
                Advance();
                return new C_Skip();

            case TokenType.Print:
                Advance();
                // Try boolean first ("print X = 0", "print true");
                // if that fails, rewind and parse an arithmetic expression ("print X + 1").
                int printStart = pos;
                try
                {
                    return new C_Print_BExp(ParseBExp());
                } catch {}
                try
                {
                    pos = printStart;
                    return new C_Print_AExp(ParseAExp());
                } catch{}
                
                throw new ParseException($"Unexpected '{Peek().Text}' at start of command (token {pos})");
            case TokenType.Read:
                Advance();
                Token readto = Expect(TokenType.Var);
                return new C_Read(readto.Text);
            case TokenType.Var:
                string name = Advance().Text;
                Expect(TokenType.Assign);
                return new C_Assign(name, ParseAExp());

            case TokenType.If:
                Advance();
                var condition = ParseBExp();
                Expect(TokenType.Then);
                var onTrue = ParseSimple();
                Expect(TokenType.Else);
                var onFalse = ParseSimple();
                return new C_If(condition, onTrue, onFalse);

            case TokenType.While:
                Advance();
                var loopCondition = ParseBExp();
                Expect(TokenType.Do);
                return new C_While(loopCondition, ParseSimple());

            case TokenType.LParen:
                Advance();
                var inner = ParseCommand();
                Expect(TokenType.RParen);
                return inner;

            default:
                throw new ParseException($"Unexpected '{Peek().Text}' at start of command (token {pos})");
        }
    }

    // ---------- arithmetic ----------

    IArithmeticExpression ParseAExp()
    {
        var left = ParseTerm();
        while (Check(TokenType.Plus) || Check(TokenType.Minus))
        {
            var op = Advance();
            var right = ParseTerm();
            left = op.Type == TokenType.Plus
                ? new A_Plus(left, right)
                : new A_Sub(left, right);
        }
        return left;
    }

    IArithmeticExpression ParseTerm()
    {
        var left = ParseFactor();
        while (Check(TokenType.Times) || Check(TokenType.Div) || Check(TokenType.Mod))
        {
            Token tok = Advance();
            switch(tok.Type)
            {
                case TokenType.Times:
                    left = new A_Mult(left, ParseFactor()); 
                    break;
                case TokenType.Div:
                    left = new A_Div(left, ParseFactor()); 
                    break;
                case TokenType.Mod:
                    left = new A_Mod(left, ParseFactor()); 
                    break;
            }
        }
        return left;
    }

    IArithmeticExpression ParseFactor()
    {
        var token = Advance();
        switch (token.Type)
        {
            case TokenType.Num:
                return new A_Value(double.Parse(token.Text, CultureInfo.InvariantCulture));

            case TokenType.Var:
                return new A_Variable(token.Text);

            case TokenType.LParen:
                var inner = ParseAExp();
                Expect(TokenType.RParen);
                return inner;
            case TokenType.Minus:
                return new A_Neg(ParseFactor());
            default:
                throw new ParseException($"Unexpected '{token.Text}' in arithmetic expression (token {pos - 1})");
        }
    }

    // ---------- boolean ----------

    IBooleanExpression ParseBExp()
    {
        var left = ParseBTerm();
        while (Check(TokenType.Or))
        {
            Advance();
            left = new B_Or(left, ParseBTerm());
        }
        return left;
    }

    IBooleanExpression ParseBTerm()
    {
        var left = ParseBFactor();
        while (Check(TokenType.And))
        {
            Advance();
            left = new B_And(left, ParseBFactor());
        }
        return left;
    }

    IBooleanExpression ParseBFactor()
    {
        switch (Peek().Type)
        {
            case TokenType.True:
                Advance();
                return new B_Value(true);

            case TokenType.False:
                Advance();
                return new B_Value(false);

            case TokenType.Not:
                Advance();
                return new B_Not(ParseBFactor());

            case TokenType.LParen:
                // "(" could open a boolean "(X = 0)" or an arithmetic "(X + 1) = 3".
                // Try boolean first; if that fails, rewind and parse a comparison.
                int saved = pos;
                try
                {
                    Advance();
                    var inner = ParseBExp();
                    Expect(TokenType.RParen);
                    return inner;
                }
                catch (ParseException)
                {
                    pos = saved;
                    return ParseComparison();
                }

            default:
                return ParseComparison();
        }
    }

    IBooleanExpression ParseComparison()
    {
        var left = ParseAExp();
        if (Check(TokenType.Equals))
        {
            Advance();
            return new B_Equals(left, ParseAExp());
        }
        if (Check(TokenType.Leq))
        {
            Advance();
            return new B_LEQ(left, ParseAExp());
        }
        if (Check(TokenType.Geq))
        {
            Advance();
            return new B_GEQ(left, ParseAExp());
        }
        if (Check(TokenType.Gt))
        {
            Advance();
            return new B_GT(left, ParseAExp());
        }
        if (Check(TokenType.Lt))
        {
            Advance();
            return new B_LT(left, ParseAExp());
        }
        throw new ParseException($"Expected '=' or '<=' but found '{Peek().Text}' (token {pos})");
    }
}
