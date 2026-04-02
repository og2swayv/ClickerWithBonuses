using System.Windows;
using System.Windows.Media;

namespace WpfApp2
{
    public class CInstantGoldSphere : CCollectable
    {
        private readonly int goldAmount;

        public CInstantGoldSphere(Point position, double size, double lifetime, int goldAmount)
            : base(position, size, lifetime)
        {
            this.goldAmount = goldAmount;
            sprite.Fill = Brushes.Gold;
        }

        public override bool OnClick(
            CPlayerClickStats clickStats,
            Player player,
            CCollectableController controller,
            Point mousePosition)
        {
            if (!IsMouseOnObject(mousePosition))
            {
                return false;
            }

            player.AddGold(new BigNumber(goldAmount));
            return true;
        }
    }
}