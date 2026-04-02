using System.Windows;
using System.Windows.Media;

namespace WpfApp2
{
    public class CSpawnRateReduceSphere : CCollectable
    {
        private readonly double spawnRateReduction;
        private readonly double effectDuration;

        public CSpawnRateReduceSphere(Point position, double size, double lifetime, double spawnRateReduction, double effectDuration)
            : base(position, size, lifetime)
        {
            this.spawnRateReduction = spawnRateReduction;
            this.effectDuration = effectDuration;
            sprite.Fill = Brushes.Orange;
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

            controller.AddTemporarySpawnRateReduction(spawnRateReduction, effectDuration);
            return true;
        }
    }
}