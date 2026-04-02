namespace WpfApp2
{
    public class CNormalEnemyTemplate : CEnemyTemplate
    {
        public CNormalEnemyTemplate()
        {
        }

        public CNormalEnemyTemplate(
            string name,
            string iconName,
            int baseLife,
            double lifeModifier,
            int baseGold,
            double goldModifier,
            double spawnChance)
            : base(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance)
        {
        }
    }
}