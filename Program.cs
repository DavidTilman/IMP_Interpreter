// Y := 1 ;
// while ¬(X = 0) do
//  ( Y := Y × X ;
//    X := X − 1 )

using IMP_Interpreter.lib;

// State start = new State(
//     new Dictionary<char, double> {
//         { 'X', 5 }
//     }
// );

// ICommand program = 
//     new C_Sequence(
//         new C_Sequence(
//             new C_Assign('Y', new A_Value(1)),
//             new C_While(
//                 new B_Not(
//                     new B_Equals(
//                         new A_Variable('X'),
//                         new A_Value(0))
//                 ),
//                 new C_Sequence(
//                     new C_Assign(
//                         'Y',
//                         new A_Mult(new A_Variable('Y'), new A_Variable('X'))
//                     ),
//                     new C_Assign(
//                         'X',
//                         new A_Sub(
//                             new A_Variable('X'),
//                             new A_Value(1)
//                         )
//                     )
//                 )
//             )
//         ),
//         new C_Print('Y'));


// IMP_Program factorial = new IMP_Program(program, start);
// factorial.Execute();

string program = "read Result;print Result";

List<Token> tok = new Lexer().Lex(program);
foreach (Token t in tok)
{
    Console.WriteLine(t);
}
Parser parser = new Parser(tok);

State state = new State(new());
IMP_Program iMP_Program = new(parser.ParseProgram(), state);
iMP_Program.Execute();