using System;
using System.Windows.Shapes;

namespace WpfApp2
{
    public class GameEventArgs : EventArgs
    {
        public IEnemy Enemy { get; set; }
        public string Message { get; set; }
        public Ellipse BonusSphere { get; set; }
        public BigNumber Damage { get; set; }
        public BigNumber Reward { get; set; }

        public GameEventArgs()
        {
            Message = "";
        }
    }
}