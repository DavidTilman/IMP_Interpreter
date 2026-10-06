/*
Command    := Simple (";" Simple)*
Simple     := "skip"
            | VAR ":=" AExp
            | "print" (BExp | AExp)
            | "read" VAR
            | "if" BExp "then" Simple "else" Simple
            | "while" BExp "do" Simple
            | "repeat" Simple "until" BExp
            | "(" Command ")"

AExp       := Term (("+" | "-") Term)*
Term       := Factor (("*" | "/" | "%") Factor)*
Factor     := "-" Factor | Power
Power      := Atom ("^" Factor)?          // right-associative, binds tighter than unary minus
Atom       := NUM | VAR | "(" AExp ")"

BExp       := BTerm ("|" BTerm)*
BTerm      := BFactor ("&" BFactor)*
BFactor    := "true" | "false"
            | "¬" BFactor
            | "(" BExp ")"
            | Comparison
Comparison := AExp ("=" | "<=" | ">=" | "<" | ">" | "!") AExp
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
            case TokenType.Inc:
                Advance();
                Token toinc = Expect(TokenType.Var);
                return new C_Assign(toinc.Text, new A_Plus(new A_Variable(toinc.Text), new A_Value(1)));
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
            case TokenType.Repeat:
                Advance();
                var commandBody = ParseSimple();
                Expect(TokenType.Until);
                return new C_Repeat(ParseBExp(), commandBody);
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
        if (Check(TokenType.Minus))
        {
            Advance();
            return new A_Neg(ParseFactor());
        }
        return ParsePower();
    }

    IArithmeticExpression ParsePower()
    {
        var left = ParseAtom();
        if (Check(TokenType.Pow))
        {
            Advance();
            // recurse into Factor (not Atom) so that 2^3^2 = 2^(3^2) and 2^-1 parses
            return new A_Pow(left, ParseFactor());
        }
        return left;
    }

    IArithmeticExpression ParseAtom()
    {
        var token = Peek();
        switch (token.Type)
        {
            case TokenType.Num:
                Advance();
                return new A_Value(double.Parse(token.Text, CultureInfo.InvariantCulture));

            case TokenType.Var:
                Advance();
                return new A_Variable(token.Text);

            case TokenType.LParen:
                Advance();
                var inner = ParseAExp();
                Expect(TokenType.RParen);
                return inner;

            default:
                throw new ParseException($"Unexpected '{token.Text}' in arithmetic expression (token {pos})");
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
        if (Check(TokenType.Neq))
        {
            Advance();
            return new B_NEQ(left, ParseAExp());
        }
        throw new ParseException($"Expected a comparison (=, <=, >=, <, >, !) but found '{Peek().Text}' (token {pos})");
    }
}
