using System.Windows;
using System.Windows.Shapes;

namespace WpfApp2
{
    public abstract class CCollectable : CObject
    {
        public CCollectable(Point position, double size, double lifetime)
            : base(position, size, lifetime)
        {
            sprite.Tag = this;
        }

        public Ellipse Sprite
        {
            get { return sprite; }
        }

        public abstract bool OnClick(
            CPlayerClickStats clickStats,
            Player player,
            CCollectableController controller,
            Point mousePosition);
    }
}