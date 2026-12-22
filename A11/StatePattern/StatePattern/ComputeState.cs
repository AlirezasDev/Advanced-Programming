namespace StatePattern
{
    public class ComputeState : CalculatorState
    {
        public ComputeState(Calculator calc) : base(calc) { }

        public override IState EnterEqual()
        {
            Calc.DisplayError("Syntax Error");
            return new ErrorState(Calc);
        }

        public override IState EnterNonZeroDigit(char c)
        {
            Calc.Display = c.ToString();
            return new AccumulateState(Calc);
        }

        public override IState EnterZeroDigit()
        {
            Calc.Display = "0";
            return new StartState(Calc);
        }

        public override IState EnterOperator(char c)
        {
            Calc.PendingOperator = c;
            return this;
        }

        public override IState EnterPoint()
        {
            Calc.Display = "0.";
            return new PointState(Calc);
        }
    }
}
