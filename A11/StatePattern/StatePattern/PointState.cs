namespace StatePattern
{
    public class PointState : AccumulateState
    {
        public PointState(Calculator calc) : base(calc) { }

        public override IState EnterPoint() => this;
    }
}
