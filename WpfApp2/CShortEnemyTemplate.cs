using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    public class CShortEnemyTemplate : CEnemyTemplate
    {
        private double shrinkPercent;

        public double ShrinkPercent
        {
            get { return shrinkPercent; }
            set { shrinkPercent = value > 0 ? value : 0.1; }
        }

        public CShortEnemyTemplate()
        {
            ShrinkPercent = 0.1;
        }

        public CShortEnemyTemplate(
            string name,
            string iconName,
            int baseLife,
            double lifeModifier,
            int baseGold,
            double goldModifier,
            double spawnChance,
            double shrinkPercent)
            : base(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance)
        {
            ShrinkPercent = shrinkPercent;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Shrink {ShrinkPercent}";
        }
    }
}