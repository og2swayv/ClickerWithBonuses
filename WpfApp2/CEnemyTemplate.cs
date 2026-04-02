namespace WpfApp2
{
    public abstract class CEnemyTemplate
    {
        private string name;
        private string iconName;
        private int baseLife;
        private double lifeModifier;
        private int baseGold;
        private double goldModifier;
        private double spawnChance;

        public string Name
        {
            get { return name; }
            set { name = string.IsNullOrWhiteSpace(value) ? "unknown" : value; }
        }

        public string IconName
        {
            get { return iconName; }
            set { iconName = string.IsNullOrWhiteSpace(value) ? "unknown.png" : value; }
        }

        public int BaseLife
        {
            get { return baseLife; }
            set { baseLife = value > 0 ? value : 1; }
        }

        public double LifeModifier
        {
            get { return lifeModifier; }
            set { lifeModifier = value > 0 ? value : 1.0; }
        }

        public int BaseGold
        {
            get { return baseGold; }
            set { baseGold = value >= 0 ? value : 0; }
        }

        public double GoldModifier
        {
            get { return goldModifier; }
            set { goldModifier = value > 0 ? value : 1.0; }
        }

        public double SpawnChance
        {
            get { return spawnChance; }
            set { spawnChance = value > 0 ? value : 1.0; }
        }

        protected CEnemyTemplate()
        {
            Name = "unknown";
            IconName = "unknown.png";
            BaseLife = 1;
            LifeModifier = 1.0;
            BaseGold = 0;
            GoldModifier = 1.0;
            SpawnChance = 1.0;
        }

        protected CEnemyTemplate(
            string name,
            string iconName,
            int baseLife,
            double lifeModifier,
            int baseGold,
            double goldModifier,
            double spawnChance)
        {
            Name = name;
            IconName = iconName;
            BaseLife = baseLife;
            LifeModifier = lifeModifier;
            BaseGold = baseGold;
            GoldModifier = goldModifier;
            SpawnChance = spawnChance;
        }

        public override string ToString()
        {
            return $"{GetType().Name} | {Name} | {IconName} | HP {BaseLife} x {LifeModifier} | Gold {BaseGold} x {GoldModifier} | Chance {SpawnChance}";
        }
    }
}