using System;

namespace WpfApp2
{
    public class GameController
    {
        private readonly EnemyRepository enemyRepository;

        public Player Player { get; private set; }
        public IEnemy CurrentEnemy { get; private set; }
        public int EncounterNumber { get; private set; }

        public event GameSceneEvent EnemySpawned;
        public event GameSceneEvent EnemyRemoved;
        public event GameSceneEvent EnemyDamaged;
        public event GameSceneEvent LogMessageAdded;

        public GameController(Player player, EnemyRepository repository, int encounterNumber)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            if (repository == null)
                throw new ArgumentNullException(nameof(repository));

            Player = player;
            enemyRepository = repository;
            EncounterNumber = encounterNumber < 1 ? 1 : encounterNumber;
        }

        public void SpawnEnemy()
        {
            CurrentEnemy = enemyRepository.CreateRandomEnemy(EncounterNumber);

            if (CurrentEnemy == null)
            {
                LogMessageAdded?.Invoke(this, new GameEventArgs
                {
                    Message = "Не удалось создать противника."
                });
                return;
            }

            EncounterNumber++;

            EnemySpawned?.Invoke(this, new GameEventArgs
            {
                Enemy = CurrentEnemy,
                Message = "Появился противник: " + CurrentEnemy.Name
            });

            LogMessageAdded?.Invoke(this, new GameEventArgs
            {
                Message = "Появился противник: " + CurrentEnemy.Name
            });
        }

        public void SpawnEnemyWithoutIncreasingWave()
        {
            CurrentEnemy = enemyRepository.CreateRandomEnemy(EncounterNumber);

            if (CurrentEnemy == null)
            {
                LogMessageAdded?.Invoke(this, new GameEventArgs
                {
                    Message = "Не удалось создать противника."
                });
                return;
            }

            EnemySpawned?.Invoke(this, new GameEventArgs
            {
                Enemy = CurrentEnemy,
                Message = "Появился противник: " + CurrentEnemy.Name
            });

            LogMessageAdded?.Invoke(this, new GameEventArgs
            {
                Message = "Появился противник: " + CurrentEnemy.Name
            });
        }

        public void AttackEnemy(CPlayerClickStats clickStats)
        {
            if (CurrentEnemy == null || Player == null)
            {
                return;
            }

            BigNumber totalDamage = Player.Damage;

            if (clickStats != null)
            {
                totalDamage = totalDamage.Multiply(clickStats.GetDamageMultiplier());
            }

            bool defeated = CurrentEnemy.TakeDamage(totalDamage, out BigNumber reward);

            EnemyDamaged?.Invoke(this, new GameEventArgs
            {
                Enemy = CurrentEnemy,
                Damage = totalDamage,
                Reward = reward,
                Message = "Нанесен урон: " + totalDamage.ToString()
            });

            LogMessageAdded?.Invoke(this, new GameEventArgs
            {
                Message = "Нанесен урон: " + totalDamage.ToString()
            });

            if (defeated)
            {
                Player.AddGold(reward);

                EnemyRemoved?.Invoke(this, new GameEventArgs
                {
                    Enemy = CurrentEnemy,
                    Reward = reward,
                    Message = "Противник побежден. Получено золото: " + reward.ToString()
                });

                LogMessageAdded?.Invoke(this, new GameEventArgs
                {
                    Message = "Противник побежден. Получено золото: " + reward.ToString()
                });

                CurrentEnemy = null;
                SpawnEnemy();
            }
        }

        public bool UpgradeDamage()
        {
            if (Player == null)
            {
                LogMessageAdded?.Invoke(this, new GameEventArgs
                {
                    Message = "Игрок не инициализирован."
                });
                return false;
            }

            bool success = Player.TryUpgrade();

            LogMessageAdded?.Invoke(this, new GameEventArgs
            {
                Message = success ? "Урон улучшен." : "Недостаточно золота для улучшения урона."
            });

            return success;
        }
    }
}