using BinaryArithmetics;
using Elements;
using System.Collections;
using UnaryArithmetics;

namespace Expressions;

interface IExpr
{
    IEnumerable<string> Variables { get; }
    bool IsConstant { get; }
    bool IsPolynomial { get; }
    int PolynomialDegree { get; }
    double Compute(IReadOnlyDictionary<string, double> variableValues);
}

abstract class Expression : IExpr
{
    protected UltraList<string> variables = [];
    public IEnumerable<string> Variables => variables;

    public void AddVariable(string variableName)
    {
        variables.Append(variableName);
    }

    public void AddVariables(IEnumerable<string> _variables)
    {
        foreach (var v in _variables)
            if (!Variables.Contains(v))
                variables. .Append(v);
    }
    public abstract bool IsConstant { get; }
    public abstract bool IsPolynomial { get; }
    public abstract int PolynomialDegree { get; }

    public abstract double Compute(IReadOnlyDictionary<string, double> variableValues);
    public abstract double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue);

    public static Expression operator +(Expression operand1, Expression operand2) => new Sum(operand1, operand2);
    public static Expression operator -(Expression operand1, Expression operand2) => new Sub(operand1, operand2);
    public static Expression operator *(Expression operand1, Expression operand2) => new Mult(operand1, operand2);
    public static Expression operator /(Expression operand1, Expression operand2) => new Div(operand1, operand2);
    public static Expression operator -(Expression operand) => new SignSwitch(operand);

    public static implicit operator Expression(double value) => new Constant(value);
    public static implicit operator Expression(string name) => new Variable(name);

    public abstract override string ToString();
}

public class UltraList<T> : IEnumerable<T>
{
    public IEnumerator<T> GetEnumerator()
    {
        throw new NotImplementedException();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public override string ToString() => $"[{String.Join(", ", this)}]";
}