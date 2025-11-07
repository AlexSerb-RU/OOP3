using Expressions;
using Fuctions;
using BinaryArithmetics;
using UnaryArithmetics;
using Elements;

// Памагити: куда можно положить эти функции??:
Sqrt sqrt(Expression operand) => new Sqrt(operand);
Pow2 pow2(Expression operand) => new Pow2(operand);
Atan atan(Expression operand) => new Atan(operand);
Acos acos(Expression operand) => new Acos(operand);
Asin asin(Expression operand) => new Asin(operand);


var x = new Variable("x");
var y = new Variable("y");
var c = new Constant(3);

var dict = new Dictionary<string, double> { ["x"] = 1, ["y"] = 2 };

var expr1 = (x - 4) * (3*x+y*y)/5;
var expr2 = (5 - 3 * c) * sqrt(16 + c * c);


Console.WriteLine(expr1.DerivativeCompute(dict, "y"));
Console.WriteLine(expr2.DerivativeCompute(dict, "x"));

Console.WriteLine(expr1.ToString());
Console.WriteLine(expr1.Variables);
//Console.WriteLine(expr1.IsConstant);
//Console.WriteLine(expr1.IsPolynomial);
//Console.WriteLine(expr1.PolynomialDegree);
//Console.WriteLine(expr1.Compute(dict));
//Console.WriteLine(expr2.ToString());
//Console.WriteLine(expr2.Variables);
//Console.WriteLine(expr2.IsConstant);
//Console.WriteLine(expr2.IsPolynomial);
//Console.WriteLine(expr2.PolynomialDegree);
//Console.WriteLine(expr2.Compute(dict));

