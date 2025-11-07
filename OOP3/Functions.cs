using Expressions;
using Abstract;

namespace Fuctions;

class Asin : Function
{
    public Asin(Expression operand) : base(operand) { }
    public override bool IsPolynomial => false;
    public override int PolynomialDegree => 0;

    public override double Compute(IReadOnlyDictionary<string, double> variableValues) =>
        Math.Asin(Operand.Compute(variableValues));
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        Operand.DerivativeCompute(variableValues, derValue) / Math.Sqrt(1 - Math.Pow(Operand.Compute(variableValues), 2));

    public override string ToString() => $"Asin({Operand.ToString()})";
}

class Acos : Function
{
    public Acos(Expression operand) : base(operand) { }
    public override bool IsPolynomial => false;
    public override int PolynomialDegree => 0;

    public override double Compute(IReadOnlyDictionary<string, double> variableValues) => Math.Acos(Operand.Compute(variableValues));
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        -Operand.DerivativeCompute(variableValues, derValue) / Math.Sqrt(1 - Math.Pow(Operand.Compute(variableValues), 2));

    public override string ToString() => $"Acos({Operand.ToString()})";
}

class Atan : Function
{
    public Atan(Expression operand) : base(operand) { }
    public override bool IsPolynomial => false;
    public override int PolynomialDegree => 0;

    public override double Compute(IReadOnlyDictionary<string, double> variableValues) =>
        Math.Atan(Operand.Compute(variableValues));
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        Operand.DerivativeCompute(variableValues, derValue) / (1 + Math.Pow(Operand.Compute(variableValues), 2));

    public override string ToString() => $"Atan({Operand.ToString()})";
}

class Pow2 : Function
{
    public Pow2(Expression operand) : base(operand) { }
    public override bool IsPolynomial => Operand.IsPolynomial;
    public override int PolynomialDegree => Operand.PolynomialDegree*2;

    public override double Compute(IReadOnlyDictionary<string, double> variableValues) => Math.Pow(Operand.Compute(variableValues), 2);
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        2 * Operand.Compute(variableValues) * Operand.DerivativeCompute(variableValues, derValue);

    public override string ToString() => $"Pow2({Operand.ToString()})";
}


class Sqrt : Function
{
    public Sqrt(Expression operand) : base(operand) { }
    public override bool IsPolynomial => Operand.IsPolynomial;
    public override int PolynomialDegree => Operand.PolynomialDegree / 2;
    
    public override double Compute(IReadOnlyDictionary<string, double> variableValues) => Math.Sqrt(Operand.Compute(variableValues));
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        Operand.DerivativeCompute(variableValues, derValue) /2 / Math.Sqrt(Operand.Compute(variableValues));

    public override string ToString() => $"Sqrt({Operand.ToString()})";
}

