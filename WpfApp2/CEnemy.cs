namespace WpfApp2
{
    public abstract class CEnemy : IEnemy
    {
        public string Name { get; private set; }
        public string IconName { get; private set; }
        public BigNumber BaseLife { get; private set; }
        public BigNumber CurrentLife { get; protected set; }
        public BigNumber Gold { get; private set; }

        protected CEnemy(string name, string iconName, BigNumber baseLife, BigNumber gold)
        {
            Name = name;
            IconName = iconName;
            BaseLife = baseLife;
            CurrentLife = new BigNumber(baseLife.ToString());
            Gold = gold;
        }

        public virtual bool TakeDamage(BigNumber damage, out BigNumber reward)
        {
            if (damage.CompareTo(CurrentLife) >= 0)
            {
                CurrentLife = BigNumber.Zero;
                reward = Gold;
                return true;
            }

            CurrentLife = CurrentLife - damage;
            reward = BigNumber.Zero;
            return false;
        }
    }
}