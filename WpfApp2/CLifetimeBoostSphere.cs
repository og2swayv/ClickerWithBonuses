using System.Windows;
using System.Windows.Media;

namespace WpfApp2
{
    public class CLifetimeBoostSphere : CCollectable
    {
        private readonly double lifetimeBonus;
        private readonly double effectDuration;

        public CLifetimeBoostSphere(Point position, double size, double lifetime, double lifetimeBonus, double effectDuration)
            : base(position, size, lifetime)
        {
            this.lifetimeBonus = lifetimeBonus;
            this.effectDuration = effectDuration;
            sprite.Fill = Brushes.LimeGreen;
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

            controller.AddTemporaryLifetimeBonus(lifetimeBonus, effectDuration);
            return true;
        }
    }
}