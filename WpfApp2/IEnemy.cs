using System.Windows;
using WpfApp2;

namespace WpfApp2
{
    public interface IEnemy
    {
        string Name { get; }
        string IconName { get; }
        BigNumber BaseLife { get; }
        BigNumber CurrentLife { get; }
        BigNumber Gold { get; }

        bool TakeDamage(BigNumber damage, out BigNumber reward);
    }
}
