using System.Windows;
using System.Windows.Media;

namespace WpfApp2
{
    public class CCooldownReduceSphere : CCollectable
    {
        private readonly double cooldownReduction;
        private readonly double effectDuration;

        public CCooldownReduceSphere(Point position, double size, double lifetime, double cooldownReduction, double effectDuration)
            : base(position, size, lifetime)
        {
            this.cooldownReduction = cooldownReduction;
            this.effectDuration = effectDuration;
            sprite.Fill = Brushes.LightBlue;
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

            clickStats.AddTemporaryCooldownReduction(cooldownReduction, effectDuration);
            return true;
        }
    }
}