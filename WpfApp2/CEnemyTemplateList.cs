using System.Collections.Generic;

namespace WpfApp2
{
    public class CEnemyTemplateList
    {
        public List<CEnemyTemplate> enemies;
        private readonly ISaveList<List<CEnemyTemplate>> _serializer = new JsonEnemySaver();

        public CEnemyTemplateList()
        {
            enemies = new List<CEnemyTemplate>();
        }

        public void AddEnemy(CEnemyTemplate enemy)
        {
            enemies.Add(enemy);
        }

        public void RemoveEnemyAt(int index)
        {
            if (index >= 0 && index < enemies.Count)
            {
                enemies.RemoveAt(index);
            }
        }

        public List<CEnemyTemplate> GetEnemies()
        {
            return enemies;
        }

        public void SaveToJson(string filePath)
        {
            _serializer.Save(enemies, filePath);
        }

        public void LoadFromJson(string filePath)
        {
            enemies = _serializer.Load(filePath);
        }
    }
}