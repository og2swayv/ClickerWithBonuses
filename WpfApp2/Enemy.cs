//namespace WpfApp2
//{
//    public class Enemy
//    {
//        public string Name { get; private set; }
//        public string IconName { get; private set; }
//        public BigNumber MaxLife { get; private set; }
//        public BigNumber CurrentLife { get; private set; }
//        public BigNumber RewardGold { get; private set; }

//        public Enemy(string name, string iconName, BigNumber maxLife, BigNumber rewardGold)
//        {
//            Name = name;
//            IconName = iconName;
//            MaxLife = maxLife;
//            CurrentLife = new BigNumber(maxLife.ToString());
//            RewardGold = rewardGold;
//        }

//        public bool TakeDamage(BigNumber damage, out BigNumber reward)
//        {
//            if (damage >= CurrentLife)
//            {
//                CurrentLife = BigNumber.Zero;
//                reward = RewardGold;
//                return true;
//            }

//            CurrentLife = CurrentLife - damage;
//            reward = BigNumber.Zero;
//            return false;
//        }
//    }
//}