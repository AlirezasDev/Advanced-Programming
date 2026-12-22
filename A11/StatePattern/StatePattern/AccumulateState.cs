namespace StatePattern
{
    public class AccumulateState : CalculatorState
    {
        public AccumulateState(Calculator calc) : base(calc) { }

        public override IState EnterEqual() => ProcessOperator(new ComputeState(Calc));

        public override IState EnterZeroDigit() => EnterNonZeroDigit('0');

        public override IState EnterNonZeroDigit(char c)
        {
            Calc.Display += c;
            return this;
        }

        public override IState EnterOperator(char c) => ProcessOperator(new ComputeState(Calc), c);

        public override IState EnterPoint()
        {
            Calc.Display += ".";
            return new PointState(Calc);
        }
    }
}
