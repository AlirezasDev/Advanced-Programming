namespace StatePattern
{
    public class ErrorState : CalculatorState
    {
        public ErrorState(Calculator calc) : base(calc) { }

        public override IState EnterEqual() => new StartState(Calc);
        public override IState EnterNonZeroDigit(char c) => new StartState(Calc);
        public override IState EnterZeroDigit() => new StartState(Calc);
        public override IState EnterOperator(char c) => new StartState(Calc);
        public override IState EnterPoint() => new StartState(Calc);
    }
}
