using System;

namespace WpfApp2
{
    public class CHealerEnemy : CEnemy
    {
        public double HealChance { get; private set; }
        public double HealPercent { get; private set; }

        private readonly Random random = new Random();

        public CHealerEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold, double healChance, double healPercent)
            : base(name, iconName, baseLife, gold)
        {
            HealChance = healChance;
            HealPercent = healPercent;
        }

        public override bool TakeDamage(BigNumber damage, out BigNumber reward)
        {
            bool defeated = base.TakeDamage(damage, out reward);

            if (!defeated)
            {
                if (random.NextDouble() <= HealChance)
                {
                    BigNumber heal = BaseLife.Multiply(0.05);
                    CurrentLife = CurrentLife + heal;

                    if (CurrentLife.CompareTo(BaseLife) > 0)
                    {
                        CurrentLife = new BigNumber(BaseLife.ToString());
                    }
                }
            }

            return defeated;
        }
    }
}