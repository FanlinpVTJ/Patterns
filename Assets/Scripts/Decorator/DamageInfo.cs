using System.Collections.Generic;
using System.Linq;

public sealed class DamageInfo
{
    private readonly Dictionary<DamageEffectType, DamageEffect> _effects;

    public float DirectDamage { get; }
    public float AreaDamage { get; }
    public float AreaRadius { get; }
    public IReadOnlyCollection<DamageEffect> Effects => _effects.Values.ToList();

    public DamageInfo(
        float directDamage,
        float areaDamage = 0f,
        float areaRadius = 0f,
        Dictionary<DamageEffectType, DamageEffect> effects = null)
    {
        DirectDamage = directDamage;
        AreaDamage = areaDamage;
        AreaRadius = areaRadius;
        _effects = effects != null
            ? new Dictionary<DamageEffectType, DamageEffect>(effects)
            : new Dictionary<DamageEffectType, DamageEffect>();
    }

    public DamageInfo ScaleDirect(float multiplier)
    {
        return new DamageInfo(DirectDamage * multiplier, AreaDamage, AreaRadius, _effects);
    }

    public DamageInfo AddDirect(float bonusDamage)
    {
        return new DamageInfo(DirectDamage + bonusDamage, AreaDamage, AreaRadius, _effects);
    }

    public DamageInfo AddArea(float areaDamage, float areaRadius)
    {
        float nextAreaDamage = AreaDamage + areaDamage;
        float nextAreaRadius = areaRadius > AreaRadius ? areaRadius : AreaRadius;
        return new DamageInfo(DirectDamage, nextAreaDamage, nextAreaRadius, _effects);
    }

    public DamageInfo AddOrUpdateEffect(DamageEffectType type, float damagePerTick, float duration, float tickInterval)
    {
        Dictionary<DamageEffectType, DamageEffect> nextEffects = new Dictionary<DamageEffectType, DamageEffect>(_effects);

        if (nextEffects.TryGetValue(type, out DamageEffect current))
        {
            float nextDamagePerTick = current.DamagePerTick + damagePerTick;
            float nextDuration = duration > current.Duration ? duration : current.Duration;
            float nextInterval = current.TickInterval <= 0f
                ? tickInterval
                : (tickInterval > 0f && tickInterval < current.TickInterval ? tickInterval : current.TickInterval);

            nextEffects[type] = new DamageEffect(type, nextDamagePerTick, nextDuration, nextInterval);
        }
        else
        {
            nextEffects[type] = new DamageEffect(type, damagePerTick, duration, tickInterval);
        }

        return new DamageInfo(DirectDamage, AreaDamage, AreaRadius, nextEffects);
    }

    public DamageInfo RemoveEffect(DamageEffectType type)
    {
        if (!_effects.ContainsKey(type))
        {
            return this;
        }

        Dictionary<DamageEffectType, DamageEffect> nextEffects = new Dictionary<DamageEffectType, DamageEffect>(_effects);
        nextEffects.Remove(type);
        return new DamageInfo(DirectDamage, AreaDamage, AreaRadius, nextEffects);
    }

    public bool HasEffect(DamageEffectType type)
    {
        return _effects.ContainsKey(type);
    }

    public DamageEffect GetEffect(DamageEffectType type)
    {
        return _effects[type];
    }

    public DamageInfo MultiplyEffectTickDamage(DamageEffectType type, float multiplier)
    {
        if (!_effects.TryGetValue(type, out DamageEffect effect))
        {
            return this;
        }

        Dictionary<DamageEffectType, DamageEffect> nextEffects = new Dictionary<DamageEffectType, DamageEffect>(_effects)
        {
            [type] = new DamageEffect(type, effect.DamagePerTick * multiplier, effect.Duration, effect.TickInterval)
        };

        return new DamageInfo(DirectDamage, AreaDamage, AreaRadius, nextEffects);
    }
}
