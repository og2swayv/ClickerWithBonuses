namespace WpfApp2
{
    public static class EnemyFactory
    {
        public static IEnemy CreateEnemy(CEnemyTemplate template, BigNumber life, BigNumber gold)
        {
            if (template.GetType() == typeof(CNormalEnemyTemplate))
            {
                return new CNormalEnemy(template.Name, template.IconName, life, gold);
            }

            if (template.GetType() == typeof(CArmoredEnemyTemplate))
            {
                CArmoredEnemyTemplate armored = (CArmoredEnemyTemplate)template;
                return new CArmoredEnemy(armored.Name, armored.IconName, life, gold, armored.Armor);
            }

            if (template.GetType() == typeof(CShortEnemyTemplate))
            {
                CShortEnemyTemplate shortEnemy = (CShortEnemyTemplate)template;
                return new CShortEnemy(shortEnemy.Name, shortEnemy.IconName, life, gold, shortEnemy.ShrinkPercent);
            }

            if (template.GetType() == typeof(CHealerEnemyTemplate))
            {
                CHealerEnemyTemplate healer = (CHealerEnemyTemplate)template;
                return new CHealerEnemy(healer.Name, healer.IconName, life, gold, healer.HealChance, healer.HealPercent);
            }

            return new CNormalEnemy(template.Name, template.IconName, life, gold);
        }
    }
}