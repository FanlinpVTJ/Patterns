public sealed class CriticalHitDamageDecorator : DamageDecorator
{
    private readonly float _multiplier;

    public CriticalHitDamageDecorator(IDamageSource wrappedDamageSource, float multiplier = 1.5f)
        : base(wrappedDamageSource)
    {
        _multiplier = multiplier;
    }

    public override float GetDamage()
    {
        return base.GetDamage() * _multiplier;
    }
}
