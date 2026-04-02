using System;
using System.Collections.Generic;

namespace WpfApp2
{
    public class EnemyRepository
    {
        private readonly CEnemyTemplateList templateList;
        private readonly List<double> normalizedChances;
        private readonly Random random;

        public int Count => templateList.GetEnemies().Count;

        public EnemyRepository()
        {
            templateList = new CEnemyTemplateList();
            normalizedChances = new List<double>();
            random = new Random();
        }

        public void LoadFromJson(string filePath)
        {
            templateList.LoadFromJson(filePath);
            NormalizeChances();
        }

        private void NormalizeChances()
        {
            normalizedChances.Clear();

            List<CEnemyTemplate> enemies = templateList.GetEnemies();

            if (enemies.Count == 0)
                return;

            double sum = 0;
            for (int i = 0; i < enemies.Count; i++)
            {
                sum += enemies[i].SpawnChance;
            }

            if (sum <= 0)
            {
                double equalChance = 1.0 / enemies.Count;
                for (int i = 0; i < enemies.Count; i++)
                {
                    normalizedChances.Add(equalChance);
                }
                return;
            }

            for (int i = 0; i < enemies.Count; i++)
            {
                normalizedChances.Add(enemies[i].SpawnChance / sum);
            }
        }

        private CEnemyTemplate FindByChance(double chance)
        {
            double sum = 0;
            List<CEnemyTemplate> enemies = templateList.GetEnemies();

            for (int i = 0; i < enemies.Count; i++)
            {
                sum += normalizedChances[i];
                if (sum >= chance)
                    return enemies[i];
            }

            return enemies[enemies.Count - 1];
        }

        public IEnemy CreateRandomEnemy(int encounterNumber)
        {
            if (templateList.GetEnemies().Count == 0)
            {
                return null;
            }

            double roll = random.NextDouble();
            CEnemyTemplate template = FindByChance(roll);

            int power = encounterNumber - 1;
            if (power < 0)
            {
                power = 0;
            }

            if (power > 5)
            {
                power = 5;
            }

            BigNumber life = new BigNumber(template.BaseLife);
            BigNumber gold = new BigNumber(template.BaseGold);

            life = life.MultiplyPow(template.LifeModifier, power);
            gold = gold.MultiplyPow(template.GoldModifier, power);

            return EnemyFactory.CreateEnemy(template, life, gold);
        }
    }
}