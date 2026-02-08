public sealed class DamageEffect
{
    public DamageEffectType Type { get; }
    public float DamagePerTick { get; }
    public float Duration { get; }
    public float TickInterval { get; }

    public DamageEffect(DamageEffectType type, float damagePerTick, float duration, float tickInterval)
    {
        Type = type;
        DamagePerTick = damagePerTick;
        Duration = duration;
        TickInterval = tickInterval;
    }
}
