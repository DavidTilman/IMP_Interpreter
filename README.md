# IMP Interpreter

An interpreter for **IMP**, the small imperative language used to teach
programming-language semantics, written in C#. Source text is lexed into tokens,
parsed by a hand-written recursive-descent parser into an AST of C# records, and
executed directly against a variable store.

```
X := 5 ;
Y := 1 ;
while ¬(X = 0) do
  ( Y := Y * X ;
    X := X - 1 ) ;
print Y
```

## Language

Keywords are lowercase; variable names start with an uppercase letter and may
contain letters and digits. All values are `double`.

### Grammar

```
Command    := Simple (";" Simple)*
Simple     := "skip"
            | VAR ":=" AExp
            | "inc" VAR
            | "print" (BExp | AExp)
            | "read" VAR
            | "if" BExp "then" Simple "else" Simple
            | "while" BExp "do" Simple
            | "repeat" Simple "until" BExp
            | "(" Command ")"

AExp       := Term (("+" | "-") Term)*
Term       := Factor (("*" | "/" | "%") Factor)*
Factor     := "-" Factor | Power
Power      := Atom ("^" Factor)?
Atom       := NUM | VAR | "(" AExp ")"

BExp       := BTerm ("|" BTerm)*
BTerm      := BFactor ("&" BFactor)*
BFactor    := "true" | "false" | "¬" BFactor | "(" BExp ")" | Comparison
Comparison := AExp ("=" | "<=" | ">=" | "<" | ">" | "!") AExp
```

- `^` is right-associative (`2^3^2 = 2^(3^2)`).
- `!` is "not equal"; `¬` is boolean negation.
- `inc X` is shorthand for `X := X + 1`.
- `read X` reads a number from standard input into `X`.
- `repeat C until B` runs `C` until `B` holds.

## Running

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run
```

`Program.cs` holds the program to run as a string; edit it to try other
programs. It prints the token stream, then executes the program. A commented-out
example in `Program.cs` also shows how to build an AST by hand (factorial).

## Source layout

| File | Description |
|------|-------------|
| `Program.cs` | Entry point: lex, parse and execute a program |
| `lib/Lexer.cs` | Tokeniser and `TokenType` |
| `lib/Parser.cs` | Recursive-descent parser (grammar in the header comment) |
| `lib/Arithmetic.cs` | Arithmetic expression records (`A_Plus`, `A_Pow`, …) |
| `lib/Boolean.cs` | Boolean expression records (`B_Equals`, `B_NEQ`, …) |
| `lib/Command.cs` | Command records (`C_Assign`, `C_While`, `C_Repeat`, …) |
| `lib/State.cs` | Variable store |
| `lib/IMP_Program.cs` | A command paired with its initial state |
