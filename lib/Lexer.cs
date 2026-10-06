using System.Text;

namespace IMP_Interpreter.lib;

public enum TokenType
{
    // keywords
    Skip, Print, While, Do, If, Then, Else, True, False, Read, Repeat, Until, Inc, Dec,
    // values
    Var, Num,
    // punctuation
    Assign, SemiColon, LParen, RParen,
    // operators
    Plus, Minus, Times, Div, Mod, Equals, Leq, Geq, Gt, Lt, Not, And, Or, Neq, Pow,
    EOF
}
public record Token (TokenType Type, string Text);


public class Lexer
{
    static readonly Dictionary<string, TokenType> keywords = new()
    {
        { "skip", TokenType.Skip },
        { "print", TokenType.Print },
        { "inc", TokenType.Inc },
        { "while", TokenType.While },
        { "do", TokenType.Do },
        { "if", TokenType.If },
        { "then", TokenType.Then },
        { "else", TokenType.Else },
        { "true", TokenType.True },
        { "false", TokenType.False },
        { "read", TokenType.Read },
        { "repeat", TokenType.Repeat },
        { "until", TokenType.Until },
    };

    // single-character tokens; ASCII and Unicode spellings map to the same type
    static readonly Dictionary<char, TokenType> symbols = new()
    {
        { ';', TokenType.SemiColon },
        { '(', TokenType.LParen },
        { ')', TokenType.RParen },
        { '+', TokenType.Plus },
        { '-', TokenType.Minus },
        { '*', TokenType.Times },
        { '=', TokenType.Equals },
        { '¬', TokenType.Not },
        { '&', TokenType.And },
        { '|', TokenType.Or },
        { '<', TokenType.Lt }, 
        { '>', TokenType.Gt },
        { '/', TokenType.Div },
        { '%', TokenType.Mod },
        { '!', TokenType.Neq },
        { '^', TokenType.Pow },
    };

    StringBuilder scratchpad = new();

    List<Token> tokens = [];
    string text = "";
    int i = 0;

    char Current => text[i];
    char Next => i + 1 < text.Length ? text[i + 1] : '\0';
    bool AtEnd => i >= text.Length;

    public List<Token> Lex(string input)
    {
        tokens = [];
        text = input;
        i = 0;

        while (!AtEnd)
        {
            if (char.IsWhiteSpace(Current))
            {
                i++;
                continue;
            }

            if (char.IsUpper(Current))
            {
                ConsumeVar();
                continue;
            }

            if (char.IsLower(Current))
            {
                ConsumeKeyword();
                continue;
            }

            if (char.IsDigit(Current))
            {
                ConsumeDouble();
                continue;
            }

            if (Current == ':' && Next == '=')
            {
                tokens.Add(new Token(TokenType.Assign, ":="));
                i += 2;
                continue;
            }

            if (Current == '<' && Next == '=')
            {
                tokens.Add(new Token(TokenType.Leq, "<="));
                i += 2;
                continue;
            }

            if (Current == '>' && Next == '=')
            {
                tokens.Add(new Token(TokenType.Geq, ">="));
                i += 2;
                continue;
            }

            if (symbols.TryGetValue(Current, out TokenType type))
            {
                tokens.Add(new Token(type, Current.ToString()));
                i++;
                continue;
            }

            throw new ArgumentException($"Invalid Char Found ('{Current}', [{i}])");
        }

        tokens.Add(new Token(TokenType.EOF, ""));
        return tokens;
    }

    private void ConsumeKeyword()
    {
        int start = i;
        while (!AtEnd && char.IsLower(Current))
        {
            scratchpad.Append(Current);
            i++;
        }

        string word = scratchpad.ToString();
        scratchpad.Clear();

        if (!keywords.TryGetValue(word, out TokenType type))
            throw new ArgumentException($"Unknown Keyword Found ('{word}', [{start}])");

        tokens.Add(new Token(type, word));
    }

    private void ConsumeVar()
    {
        int start = i;
        while (!AtEnd && char.IsLetterOrDigit(Current))
        {
            scratchpad.Append(Current);
            i++;
        }

        string word = scratchpad.ToString();
        scratchpad.Clear();

        tokens.Add(new Token(TokenType.Var, word));
    }

    private void ConsumeDouble()
    {
        bool seenDot = false;
        while (!AtEnd && (char.IsDigit(Current) || (Current == '.' && !seenDot)))
        {
            if (Current == '.') seenDot = true;
            scratchpad.Append(Current);
            i++;
        }

        tokens.Add(new Token(TokenType.Num, scratchpad.ToString()));
        scratchpad.Clear();
    }
}
