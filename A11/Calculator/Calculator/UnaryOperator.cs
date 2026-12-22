using System.IO;

namespace Calculator
{
    public abstract class UnaryOperator : Expression, IOperator
    {
        protected Expression Operand;

        public UnaryOperator()
        {
        }

        public UnaryOperator(TextReader reader)
        {
            Operand = GetNextExpression(reader);
        }

        public abstract string OperatorSymbol { get; }

        public sealed override string ToString() => $"{OperatorSymbol}({Operand})";
    }
}
