using System.Windows;
using System.Windows.Media;

namespace WpfApp2
{
    public class CPointGiverSphere : CCollectable
    {
        public CPointGiverSphere(Point position, double size, double lifetime)
            : base(position, size, lifetime)
        {
            sprite.Fill = Brushes.BlueViolet;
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

            controller.IncreasePoints(GetPointsValue());
            return true;
        }
    }
}