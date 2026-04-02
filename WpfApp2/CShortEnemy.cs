namespace WpfApp2
{
    public class CShortEnemy : CEnemy
    {
        public double ShrinkPercent { get; private set; }

        public CShortEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold, double shrinkPercent)
            : base(name, iconName, baseLife, gold)
        {
            ShrinkPercent = shrinkPercent;
        }

        public override bool TakeDamage(BigNumber damage, out BigNumber reward)
        {
            return base.TakeDamage(damage, out reward);
        }
    }
}