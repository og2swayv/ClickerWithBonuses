namespace WpfApp2
{
    public class Player
    {
        public BigNumber Gold { get; private set; }
        public BigNumber Damage { get; private set; }
        public BigNumber UpgradeCost { get; private set; }
        public int Level { get; private set; }

        public Player()
        {
            Gold = new BigNumber(0);
            Damage = new BigNumber(1);
            UpgradeCost = new BigNumber(10);
            Level = 1;
        }

        public Player(BigNumber gold, BigNumber damage, BigNumber upgradeCost, int level)
        {
            Gold = gold;
            Damage = damage;
            UpgradeCost = upgradeCost;
            Level = level;
        }

        public void AddGold(BigNumber gold)
        {
            Gold = Gold + gold;
        }

        public bool TrySpendGold(BigNumber cost)
        {
            if (Gold.CompareTo(cost) < 0)
            {
                return false;
            }

            Gold = Gold - cost;
            return true;
        }

        public bool TryUpgrade()
        {
            if (Gold.CompareTo(UpgradeCost) < 0)
            {
                return false;
            }

            Gold = Gold - UpgradeCost;
            Level = Level + 1;

            Damage = Damage + new BigNumber(1);
            UpgradeCost = UpgradeCost + new BigNumber(5);

            return true;
        }
    }
}