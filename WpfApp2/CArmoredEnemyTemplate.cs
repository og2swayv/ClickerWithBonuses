namespace WpfApp2
{
    public class CArmoredEnemyTemplate : CEnemyTemplate
    {
        private double armor;

        public double Armor
        {
            get { return armor; }
            set { armor = value > 0 ? value : 25; }
        }

        public CArmoredEnemyTemplate()
        {
            Armor = 25;
        }

        public CArmoredEnemyTemplate(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance, double armor)
            : base(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance)
        {
            Armor = armor;
        }
    }
}