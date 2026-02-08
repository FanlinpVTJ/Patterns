public sealed class PoisonDamageDecorator : DamageDecorator
{
    private readonly float _bonusDamage;

    public PoisonDamageDecorator(IDamageSource wrappedDamageSource, float bonusDamage = 8f)
        : base(wrappedDamageSource)
    {
        _bonusDamage = bonusDamage;
    }

    public override float GetDamage()
    {
        return base.GetDamage() + _bonusDamage;
    }
}
