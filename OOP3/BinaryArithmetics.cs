using Abstract;
using Elements;
using Expressions;
using Fuctions;

namespace BinaryArithmetics;

class Sum : BinaryOperation
{
    public Sum(Expression operand1, Expression operand2) : base(operand1, operand2) { }
    public override bool IsPolynomial => Operand1.IsPolynomial && Operand2.IsPolynomial;
    public override int PolynomialDegree => Math.Max(Operand1.PolynomialDegree, Operand2.PolynomialDegree);

    public override double Compute(IReadOnlyDictionary<string, double> variableValues) =>
        Operand1.Compute(variableValues) + Operand2.Compute(variableValues);
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) => 
        Operand1.DerivativeCompute(variableValues, derValue) + Operand2.DerivativeCompute(variableValues, derValue);

    public override string ToString() => 
        $"({Operand1.ToString()} + {Operand2.ToString()})";
}

class Mult : BinaryOperation
{
    public Mult(Expression operand1, Expression operand2) : base(operand1, operand2) { }
    public override bool IsPolynomial => Operand1.IsPolynomial && Operand2.IsPolynomial;
    public override int PolynomialDegree => Operand1.PolynomialDegree + Operand2.PolynomialDegree;
    public override double Compute(IReadOnlyDictionary<string, double> variableValues) => 
        Operand1.Compute(variableValues) * Operand2.Compute(variableValues);
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) => 
        Operand1.DerivativeCompute(variableValues, derValue) * Operand2.Compute(variableValues)
            + Operand1.Compute(variableValues) * Operand2.DerivativeCompute(variableValues, derValue);

    public override string ToString() => $"{Operand1.ToString()} * {Operand2.ToString()}";
}

class Sub : BinaryOperation
{
    public Sub(Expression operand1, Expression operand2) : base(operand1, operand2) { }
    public override bool IsPolynomial => Operand1.IsPolynomial && Operand2.IsPolynomial;
    public override int PolynomialDegree => Math.Max(Operand1.PolynomialDegree, Operand2.PolynomialDegree);
    public override double Compute(IReadOnlyDictionary<string, double> variableValues) => 
        Operand1.Compute(variableValues) - Operand2.Compute(variableValues);
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        Operand1.DerivativeCompute(variableValues, derValue) - Operand2.DerivativeCompute(variableValues, derValue);

    public override string ToString() => $"({Operand1.ToString()} - {Operand2.ToString()})";
}

class Div : BinaryOperation
{
    public Div(Expression operand1, Expression operand2) : base(operand1, operand2) { }
    public override bool IsPolynomial => Operand1.IsPolynomial && Operand2.IsPolynomial;
    public override int PolynomialDegree => Operand1.PolynomialDegree - Operand2.PolynomialDegree;
    public override double Compute(IReadOnlyDictionary<string, double> variableValues) =>
        Operand1.Compute(variableValues) / Operand2.Compute(variableValues);
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        (Operand1.DerivativeCompute(variableValues, derValue) * Operand2.Compute(variableValues)
            + Operand1.Compute(variableValues) * Operand2.DerivativeCompute(variableValues, derValue))
            / Math.Pow(Operand2.Compute(variableValues), 2);

    public override string ToString() => $"{Operand1.ToString()} / {Operand2.ToString()}";
}

