using System;

namespace WpfApp2
{
    public class CTimerValue
    {
        public double MaxValue { get; private set; }
        public double CurrentValue { get; private set; }

        public CTimerValue(double maxValue)
        {
            MaxValue = Math.Max(0.1, maxValue);
            CurrentValue = 0;
        }

        public void Update(double dt)
        {
            if (CurrentValue > 0)
            {
                CurrentValue -= dt;

                if (CurrentValue < 0)
                {
                    CurrentValue = 0;
                }
            }
        }

        public bool IsReady()
        {
            return CurrentValue <= 0;
        }

        public void Reset()
        {
            CurrentValue = MaxValue;
        }

        public void Reset(double newValue)
        {
            CurrentValue = Math.Max(0, newValue);
        }

        public void SetMaxValue(double maxValue)
        {
            MaxValue = Math.Max(0.1, maxValue);
        }
    }
}