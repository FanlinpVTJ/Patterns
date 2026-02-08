public sealed class IceDamageDecorator : DamageDecorator
{
    private readonly float _bonusDamage;

    public IceDamageDecorator(IDamageSource wrappedDamageSource, float bonusDamage = 10f)
        : base(wrappedDamageSource)
    {
        _bonusDamage = bonusDamage;
    }

    public override DamageInfo GetDamageInfo()
    {
        return base.GetDamageInfo()
            .AddDirect(_bonusDamage)
            .AddOrUpdateEffect(DamageEffectType.Chilled, 0f, 2f, 0f);
    }
}
