using System.IO;

namespace Calculator
{
    public class SquareOperator : UnaryOperator
    {
        public SquareOperator(TextReader reader) : base(reader) { }
        public override string OperatorSymbol => "Square";
        public override double Evaluate()
        {
            double val = Operand.Evaluate();
            return val * val;
        }
    }
}
