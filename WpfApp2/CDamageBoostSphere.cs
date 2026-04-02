using System.Windows;
using System.Windows.Media;

namespace WpfApp2
{
    public class CDamageBoostSphere : CCollectable
    {
        private readonly double damageMultiplier;
        private readonly double effectDuration;

        public CDamageBoostSphere(Point position, double size, double lifetime, double damageMultiplier, double effectDuration)
            : base(position, size, lifetime)
        {
            this.damageMultiplier = damageMultiplier;
            this.effectDuration = effectDuration;
            sprite.Fill = Brushes.Red;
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

            clickStats.AddTemporaryDamageMultiplier(damageMultiplier, effectDuration);
            return true;
        }
    }
}