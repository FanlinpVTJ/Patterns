public static class DamageEffectInteractionResolver
{
    public static DamageInfo Resolve(DamageInfo info)
    {
        DamageInfo resolved = info;

        if (resolved.HasEffect(DamageEffectType.Burning) && resolved.HasEffect(DamageEffectType.Chilled))
        {
            resolved = resolved.RemoveEffect(DamageEffectType.Burning);
            resolved = resolved.RemoveEffect(DamageEffectType.Chilled);
        }

        if (resolved.HasEffect(DamageEffectType.Burning) && resolved.HasEffect(DamageEffectType.Poisoned))
        {
            DamageEffect burning = resolved.GetEffect(DamageEffectType.Burning);
            resolved = resolved.RemoveEffect(DamageEffectType.Burning);
            resolved = resolved.AddOrUpdateEffect(
                DamageEffectType.Burning,
                burning.DamagePerTick * 1.5f,
                burning.Duration,
                burning.TickInterval);
        }

        return resolved;
    }
}
