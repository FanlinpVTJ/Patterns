public sealed class FireDamageDecorator : DamageDecorator
{
    private readonly float _bonusDamage;

    public FireDamageDecorator(IDamageSource wrappedDamageSource, float bonusDamage = 12f)
        : base(wrappedDamageSource)
    {
        _bonusDamage = bonusDamage;
    }

    public override DamageInfo GetDamageInfo()
    {
        return base.GetDamageInfo()
            .AddDirect(_bonusDamage)
            .AddOrUpdateEffect(DamageEffectType.Burning, 5f, 4f, 1f);
    }
}
