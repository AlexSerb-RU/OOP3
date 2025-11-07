using Elements;
using Expressions;
using Fuctions;
using System.Reflection.Emit;
//using BinaryArithmetics;

namespace Abstract;
abstract class UnaryOperation : Expression
{
    public UnaryOperation(Expression operand)
    {
        Operand = operand;
        //variables = Operand.variables;
        AddVariables(Operand.Variables);
    }

    public Expression Operand;
    public override bool IsConstant => Operand.IsConstant;
    public override bool IsPolynomial => Operand.IsPolynomial;
    public override int PolynomialDegree => Operand.PolynomialDegree;
    
}

abstract class BinaryOperation : Expression
{
    public BinaryOperation(Expression operand1, Expression operand2)
    {
        Operand1 = operand1;
        Operand2 = operand2;
        //Variables = Operand1.Variables.Union(Operand2.Variables);
        AddVariables(Operand1.Variables);
        AddVariables(Operand2.Variables);
    }

    public Expression Operand1;
    public Expression Operand2;
    public override bool IsConstant => Operand1.IsConstant && Operand2.IsConstant;
}

abstract class Function : Expression
{
    public Function(Expression operand)
    {
        Operand = operand;
        //Variables = Operand.Variables;
        AddVariables(Operand.Variables);
    }

    public Expression Operand;
    public override bool IsConstant => Operand.IsConstant;
}