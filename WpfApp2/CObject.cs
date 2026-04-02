using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp2
{
    public class CObject
    {
        protected Point position;
        protected Size size;
        protected double lifetime;
        protected Ellipse sprite;
        protected double pointsValue;

        public CObject(Point position, double size, double lifetime)
        {
            this.position = position;
            this.size = new Size(size, size);
            this.lifetime = lifetime;

            sprite = new Ellipse();
            sprite.Fill = Brushes.BlueViolet;
            sprite.StrokeThickness = 2;
            sprite.Stroke = Brushes.Black;

            sprite.HorizontalAlignment = HorizontalAlignment.Center;
            sprite.VerticalAlignment = VerticalAlignment.Center;

            sprite.Width = this.size.Width;
            sprite.Height = this.size.Height;
            sprite.RenderTransform = new TranslateTransform(position.X, position.Y);

            pointsValue = ((1.0 / this.size.Width) / lifetime) * 1000.0;
        }

        public Ellipse GetShape()
        {
            return sprite;
        }

        public double GetPointsValue()
        {
            return pointsValue;
        }

        public bool IsMouseOnObject(Point mousePosition)
        {
            return mousePosition.X >= position.X &&
                   mousePosition.X <= position.X + size.Width &&
                   mousePosition.Y >= position.Y &&
                   mousePosition.Y <= position.Y + size.Height;
        }

        public bool UpdateLifetime(double dt)
        {
            lifetime -= dt;
            return lifetime <= 0;
        }
    }
}