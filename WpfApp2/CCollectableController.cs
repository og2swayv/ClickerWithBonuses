using System;
using System.Collections.Generic;
using System.Windows;

namespace WpfApp2
{
    public class CCollectableController
    {
        private class TimedEffect
        {
            public double Value { get; set; }
            public double RemainingTime { get; set; }

            public TimedEffect(double value, double remainingTime)
            {
                Value = value;
                RemainingTime = remainingTime;
            }
        }

        private readonly List<CCollectable> objects;
        private readonly Random rng;
        private readonly Size sceneSize;

        private readonly double minLifetime;
        private readonly double maxLifetime;
        private readonly double minSpriteSize;
        private readonly double maxSpriteSize;

        private readonly List<TimedEffect> lifetimeBonuses;
        private readonly List<TimedEffect> spawnRateReductions;

        private double points;

        public IReadOnlyList<CCollectable> Objects
        {
            get { return objects.AsReadOnly(); }
        }

        public double Points
        {
            get { return points; }
        }

        public event Action<CCollectable, string> CollectableSpawned;
        public event Action<CCollectable, string> CollectableRemoved;
        public event Action<string> LogMessageAdded;

        public CCollectableController(Size sceneSize)
        {
            rng = new Random();
            objects = new List<CCollectable>();
            this.sceneSize = sceneSize;

            points = 0;

            minLifetime = 1;
            maxLifetime = 5;

            minSpriteSize = 20;
            maxSpriteSize = 45;

            lifetimeBonuses = new List<TimedEffect>();
            spawnRateReductions = new List<TimedEffect>();
        }

        public void Update(double dt)
        {
            UpdateEffects(lifetimeBonuses, dt);
            UpdateEffects(spawnRateReductions, dt);

            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].UpdateLifetime(dt))
                {
                    RemoveCollectable(objects[i], "Объект исчез из-за окончания времени жизни.");
                }
            }
        }

        private void UpdateEffects(List<TimedEffect> effects, double dt)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                effects[i].RemainingTime -= dt;

                if (effects[i].RemainingTime <= 0)
                {
                    effects.RemoveAt(i);
                }
            }
        }

        public void IncreasePoints(double value)
        {
            points += value;
            LogMessageAdded?.Invoke("Получено очков: " + value.ToString("0.##") + ". Всего очков: " + points.ToString("0.##"));
        }

        public void AddTemporaryLifetimeBonus(double value, double durationSeconds)
        {
            lifetimeBonuses.Add(new TimedEffect(value, durationSeconds));
            LogMessageAdded?.Invoke("Активирован бонус: увеличение времени жизни сфер на " + value.ToString("0.##") + " сек.");
        }

        public void AddTemporarySpawnRateReduction(double value, double durationSeconds)
        {
            spawnRateReductions.Add(new TimedEffect(value, durationSeconds));
            LogMessageAdded?.Invoke("Активирован бонус: ускорение появления сфер.");
        }

        public bool HandleClick(
            CCollectable collectable,
            Point mousePosition,
            CPlayerClickStats clickStats,
            Player player)
        {
            if (collectable == null)
            {
                return false;
            }

            if (!objects.Contains(collectable))
            {
                return false;
            }

            bool clicked = collectable.OnClick(clickStats, player, this, mousePosition);

            if (clicked)
            {
                RemoveCollectable(collectable, GetCollectablePickupMessage(collectable));
                return true;
            }

            return false;
        }

        private string GetCollectablePickupMessage(CCollectable collectable)
        {
            if (collectable is CPointGiverSphere)
                return "Сфера очков собрана.";

            if (collectable is CInstantGoldSphere)
                return "Сфера золота собрана.";

            if (collectable is CCooldownReduceSphere)
                return "Сфера уменьшения перезарядки собрана.";

            if (collectable is CDamageBoostSphere)
                return "Сфера увеличения урона собрана.";

            if (collectable is CLifetimeBoostSphere)
                return "Сфера увеличения времени жизни собрана.";

            if (collectable is CSpawnRateReduceSphere)
                return "Сфера ускорения появления собрана.";

            return "Объект собран.";
        }

        public void SpawnRandomCollectable()
        {
            double size = minSpriteSize + rng.NextDouble() * (maxSpriteSize - minSpriteSize);
            double lifetime = minLifetime + rng.NextDouble() * (maxLifetime - minLifetime);
            lifetime += GetCurrentLifetimeBonus();

            double x = rng.NextDouble() * Math.Max(1, sceneSize.Width - size);
            double y = rng.NextDouble() * Math.Max(1, sceneSize.Height - size);

            Point position = new Point(x, y);

            int type = rng.Next(6);
            CCollectable obj;

            switch (type)
            {
                case 0:
                    obj = new CPointGiverSphere(position, size, lifetime);
                    break;
                case 1:
                    obj = new CInstantGoldSphere(position, size, lifetime, 5);
                    break;
                case 2:
                    obj = new CCooldownReduceSphere(position, size, lifetime, 0.15, 5.0);
                    break;
                case 3:
                    obj = new CDamageBoostSphere(position, size, lifetime, 2.0, 5.0);
                    break;
                case 4:
                    obj = new CLifetimeBoostSphere(position, size, lifetime, 2.0, 5.0);
                    break;
                default:
                    obj = new CSpawnRateReduceSphere(position, size, lifetime, 0.3, 5.0);
                    break;
            }

            objects.Add(obj);

            CollectableSpawned?.Invoke(obj, "Появилась бонусная сфера.");
            LogMessageAdded?.Invoke("Появилась бонусная сфера: " + obj.GetType().Name);
        }

        private double GetCurrentLifetimeBonus()
        {
            double total = 0;

            for (int i = 0; i < lifetimeBonuses.Count; i++)
            {
                total += lifetimeBonuses[i].Value;
            }

            return total;
        }

        public void RemoveCollectable(CCollectable collectable, string message)
        {
            if (collectable == null)
            {
                return;
            }

            if (objects.Remove(collectable))
            {
                CollectableRemoved?.Invoke(collectable, message);
                LogMessageAdded?.Invoke(message);
            }
        }
    }
}