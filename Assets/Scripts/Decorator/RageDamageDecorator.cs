public sealed class RageDamageDecorator : DamageDecorator
{
    private readonly float _multiplier;

    public RageDamageDecorator(IDamageSource wrappedDamageSource, float multiplier = 1.25f)
        : base(wrappedDamageSource)
    {
        _multiplier = multiplier;
    }

    public override DamageInfo GetDamageInfo()
    {
        return base.GetDamageInfo().ScaleDirect(_multiplier);
    }
}
