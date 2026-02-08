public sealed class PoisonDamageDecorator : DamageDecorator
{
    private readonly float _bonusDamage;

    public PoisonDamageDecorator(IDamageSource wrappedDamageSource, float bonusDamage = 8f)
        : base(wrappedDamageSource)
    {
        _bonusDamage = bonusDamage;
    }

    public override DamageInfo GetDamageInfo()
    {
        return base.GetDamageInfo().AddDirect(_bonusDamage);
    }
}
