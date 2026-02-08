public sealed class AreaDamageDecorator : DamageDecorator
{
    private readonly float _areaDamage;
    private readonly float _radius;

    public AreaDamageDecorator(IDamageSource wrappedDamageSource, float areaDamage = 14f, float radius = 3.5f)
        : base(wrappedDamageSource)
    {
        _areaDamage = areaDamage;
        _radius = radius;
    }

    public override DamageInfo GetDamageInfo()
    {
        return base.GetDamageInfo().AddArea(_areaDamage, _radius);
    }
}
