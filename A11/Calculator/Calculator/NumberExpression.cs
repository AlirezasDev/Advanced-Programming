using System;
using System.Globalization;

namespace Calculator
{
    public class NumberExpression : Expression
    {
        protected double Number;

        public NumberExpression(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                Number = 0;
            }
            else
            {
                Number = double.Parse(line.Trim(), CultureInfo.InvariantCulture);
            }
        }

        public override double Evaluate() => Number;

        public override string ToString() => Number.ToString(CultureInfo.InvariantCulture);
    }
}
