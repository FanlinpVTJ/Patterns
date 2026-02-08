public sealed class DamageInfo
{
    public float DirectDamage { get; }
    public float AreaDamage { get; }
    public float AreaRadius { get; }
    public float DamagePerTick { get; }
    public float DotDuration { get; }
    public float DotTickInterval { get; }

    public DamageInfo(
        float directDamage,
        float areaDamage = 0f,
        float areaRadius = 0f,
        float damagePerTick = 0f,
        float dotDuration = 0f,
        float dotTickInterval = 0f)
    {
        DirectDamage = directDamage;
        AreaDamage = areaDamage;
        AreaRadius = areaRadius;
        DamagePerTick = damagePerTick;
        DotDuration = dotDuration;
        DotTickInterval = dotTickInterval;
    }

    public DamageInfo ScaleDirect(float multiplier)
    {
        return new DamageInfo(
            DirectDamage * multiplier,
            AreaDamage,
            AreaRadius,
            DamagePerTick,
            DotDuration,
            DotTickInterval);
    }

    public DamageInfo AddDirect(float bonusDamage)
    {
        return new DamageInfo(
            DirectDamage + bonusDamage,
            AreaDamage,
            AreaRadius,
            DamagePerTick,
            DotDuration,
            DotTickInterval);
    }

    public DamageInfo AddArea(float areaDamage, float areaRadius)
    {
        float nextAreaDamage = AreaDamage + areaDamage;
        float nextAreaRadius = areaRadius > AreaRadius ? areaRadius : AreaRadius;
        return new DamageInfo(
            DirectDamage,
            nextAreaDamage,
            nextAreaRadius,
            DamagePerTick,
            DotDuration,
            DotTickInterval);
    }

    public DamageInfo AddPeriodic(float damagePerTick, float duration, float tickInterval)
    {
        float nextTickDamage = DamagePerTick + damagePerTick;
        float nextDuration = duration > DotDuration ? duration : DotDuration;
        float nextInterval = DotTickInterval <= 0f
            ? tickInterval
            : (tickInterval > 0f && tickInterval < DotTickInterval ? tickInterval : DotTickInterval);

        return new DamageInfo(
            DirectDamage,
            AreaDamage,
            AreaRadius,
            nextTickDamage,
            nextDuration,
            nextInterval);
    }
}
