namespace WpfApp2
{
    public class CArmoredEnemy : CEnemy
    {
        public double Armor { get; private set; }

        public CArmoredEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold, double armor)
            : base(name, iconName, baseLife, gold)
        {
            Armor = armor;
        }

        public override bool TakeDamage(BigNumber damage, out BigNumber reward)
        {
            double factor = 1.0 - Armor / 100.0;

            if (factor < 0.5)
            {
                factor = 0.5;
            }

            BigNumber reducedDamage = damage.Multiply(factor);

            if (reducedDamage.IsZero())
            {
                reducedDamage = new BigNumber(1);
            }

            return base.TakeDamage(reducedDamage, out reward);
        }
    }
}