using Abstract;
using Expressions;

namespace Elements;

class Variable : Expression
{
    public Variable(string name) => AddVariable(name);
    public override bool IsConstant => false;
    public override bool IsPolynomial => true;
    public override int PolynomialDegree => 1;
    public override double Compute(IReadOnlyDictionary<string, double> variableValues) => variableValues[Variables.First()];
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue)
    {
        if (derValue == Variables.First()) return 1;
        return 0;
    }
    public override string ToString() => Variables.First();
}

class Constant : Expression
{
    public Constant(double value)
    {
        Value = value;
    }
    public double Value { get; }
    public override bool IsConstant => true;
    public override bool IsPolynomial => true;
    public override int PolynomialDegree => 0;
    public override double Compute(IReadOnlyDictionary<string, double> variableValues) => Value;
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) => 0;
    public override string ToString() => $"{Value}";
    
}


