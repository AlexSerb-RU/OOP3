using Abstract;
using Elements;
using Expressions;

namespace UnaryArithmetics;

class SignSwitch : UnaryOperation
{
    public SignSwitch(Expression operand) : base(operand) { }

    public override double Compute(IReadOnlyDictionary<string, double> variableValues) =>
        -Operand.Compute(variableValues);
    public override double DerivativeCompute(IReadOnlyDictionary<string, double> variableValues, string derValue) =>
        -Operand.DerivativeCompute(variableValues, derValue);
    public override string ToString() => $"(-{Operand.ToString()})";
}
