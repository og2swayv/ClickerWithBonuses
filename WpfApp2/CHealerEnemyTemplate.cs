using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    public class CHealerEnemyTemplate : CEnemyTemplate
    {
        private double healChance;
        private double healPercent;

        public double HealChance
        {
            get { return healChance; }
            set { healChance = value >= 0 && value <= 1 ? value : 0.2; }
        }

        public double HealPercent
        {
            get { return healPercent; }
            set { healPercent = value > 0 ? value : 0.1; }
        }

        public CHealerEnemyTemplate()
        {
            HealChance = 0.2;
            HealPercent = 0.1;
        }

        public CHealerEnemyTemplate(
            string name,
            string iconName,
            int baseLife,
            double lifeModifier,
            int baseGold,
            double goldModifier,
            double spawnChance,
            double healChance,
            double healPercent)
            : base(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance)
        {
            HealChance = healChance;
            HealPercent = healPercent;
        }

        public override string ToString()
        {
            return base.ToString() + $" | HealChance {HealChance} | HealPercent {HealPercent}";
        }
    }
}