public sealed class BasicDamageSource : IDamageSource
{
    private readonly float _baseDamage;

    public BasicDamageSource(float baseDamage)
    {
        _baseDamage = baseDamage;
    }

    public DamageInfo GetDamageInfo()
    {
        return new DamageInfo(_baseDamage);
    }
}
