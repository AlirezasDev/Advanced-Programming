using System;

namespace StatePattern
{
    public abstract class CalculatorState : IState
    {
        public Calculator Calc { get; }
        public CalculatorState(Calculator calc) => Calc = calc;

        public virtual IState EnterEqual() => this;
        public virtual IState EnterZeroDigit() => this;
        public virtual IState EnterNonZeroDigit(char c) => this;
        public virtual IState EnterOperator(char c) => this;
        public virtual IState EnterPoint() => this;

        protected IState ProcessOperator(IState nextState, char? op = null)
        {
            try
            {
                Calc.Evalute();
                Calc.UpdateDisplay();
                Calc.PendingOperator = op;
                return nextState;
            }
            catch (Exception e)
            {
                Calc.DisplayError(e.Message);
                return new ErrorState(Calc);
            }
        }
    }
}
