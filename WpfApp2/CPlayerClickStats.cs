using System;
using System.Collections.Generic;

namespace WpfApp2
{
    public class CPlayerClickStats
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

        private readonly List<TimedEffect> cooldownReductions;
        private readonly List<TimedEffect> damageMultipliers;

        private double baseCooldown;

        public CTimerValue ClickCooldown { get; private set; }
        public BigNumber CooldownUpgradeCost { get; private set; }

        public CPlayerClickStats()
        {
            baseCooldown = 0.5;
            ClickCooldown = new CTimerValue(baseCooldown);
            CooldownUpgradeCost = new BigNumber(20);

            cooldownReductions = new List<TimedEffect>();
            damageMultipliers = new List<TimedEffect>();
        }

        public void Update(double dt)
        {
            ClickCooldown.Update(dt);
            UpdateEffects(cooldownReductions, dt);
            UpdateEffects(damageMultipliers, dt);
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

        public bool CanClick()
        {
            return ClickCooldown.IsReady();
        }

        public void RegisterClick()
        {
            double finalCooldown = baseCooldown - GetCurrentCooldownReduction();

            if (finalCooldown < 0.1)
            {
                finalCooldown = 0.1;
            }

            ClickCooldown.Reset(finalCooldown);
        }

        public double GetRemainingCooldown()
        {
            return ClickCooldown.CurrentValue;
        }

        public double GetBaseCooldown()
        {
            return baseCooldown;
        }

        public bool TryUpgradeCooldown(Player player)
        {
            if (player == null)
            {
                return false;
            }

            if (!player.TrySpendGold(CooldownUpgradeCost))
            {
                return false;
            }

            baseCooldown -= 0.05;

            if (baseCooldown < 0.1)
            {
                baseCooldown = 0.1;
            }

            ClickCooldown.SetMaxValue(baseCooldown);
            CooldownUpgradeCost = CooldownUpgradeCost + new BigNumber(10);

            return true;
        }

        public void AddTemporaryCooldownReduction(double value, double durationSeconds)
        {
            cooldownReductions.Add(new TimedEffect(value, durationSeconds));
        }

        public double GetCurrentCooldownReduction()
        {
            double total = 0;

            for (int i = 0; i < cooldownReductions.Count; i++)
            {
                total += cooldownReductions[i].Value;
            }

            return total;
        }

        public void AddTemporaryDamageMultiplier(double value, double durationSeconds)
        {
            damageMultipliers.Add(new TimedEffect(value, durationSeconds));
        }

        public double GetDamageMultiplier()
        {
            double result = 1.0;

            for (int i = 0; i < damageMultipliers.Count; i++)
            {
                result *= damageMultipliers[i].Value;
            }

            return result;
        }
    }
}