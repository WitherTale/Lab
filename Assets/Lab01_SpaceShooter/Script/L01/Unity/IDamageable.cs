
namespace Lab01
{
    public interface IDamageable
    {
        bool IsPlayer { get; }

        void TakeDamage(int damage);
    }
}
