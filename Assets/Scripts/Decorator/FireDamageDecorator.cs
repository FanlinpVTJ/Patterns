public sealed class FireDamageDecorator : DamageDecorator
{
    private readonly float _bonusDamage;

    public FireDamageDecorator(IDamageSource wrappedDamageSource, float bonusDamage = 12f)
        : base(wrappedDamageSource)
    {
        _bonusDamage = bonusDamage;
    }

    public override float GetDamage()
    {
        return base.GetDamage() + _bonusDamage;
    }
}
