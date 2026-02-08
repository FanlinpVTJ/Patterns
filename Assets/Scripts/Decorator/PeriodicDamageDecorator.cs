public sealed class PeriodicDamageDecorator : DamageDecorator
{
    private readonly float _damagePerTick;
    private readonly float _duration;
    private readonly float _tickInterval;

    public PeriodicDamageDecorator(
        IDamageSource wrappedDamageSource,
        float damagePerTick = 6f,
        float duration = 5f,
        float tickInterval = 1f)
        : base(wrappedDamageSource)
    {
        _damagePerTick = damagePerTick;
        _duration = duration;
        _tickInterval = tickInterval;
    }

    public override DamageInfo GetDamageInfo()
    {
        return base.GetDamageInfo().AddOrUpdateEffect(
            DamageEffectType.Bleeding,
            _damagePerTick,
            _duration,
            _tickInterval);
    }
}
