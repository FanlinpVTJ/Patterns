public static class DamageEffectInteractionResolver
{
    private static readonly DamageEffectInteractionRule[] Rules =
    {
        new DamageEffectInteractionRule(
            new[] { DamageEffectType.Burning, DamageEffectType.Chilled },
            DamageEffectInteractionActionType.RemoveRequiredEffects),

        new DamageEffectInteractionRule(
            new[] { DamageEffectType.Burning, DamageEffectType.Poisoned },
            DamageEffectInteractionActionType.MultiplyTargetTickDamage,
            targetEffect: DamageEffectType.Burning,
            multiplier: 1.5f)
    };

    public static DamageInfo Resolve(DamageInfo info)
    {
        DamageInfo resolved = info;

        foreach (DamageEffectInteractionRule rule in Rules)
        {
            if (!IsRuleApplicable(resolved, rule))
            {
                continue;
            }

            resolved = ApplyRule(resolved, rule);
        }

        return resolved;
    }

    private static bool IsRuleApplicable(DamageInfo info, DamageEffectInteractionRule rule)
    {
        foreach (DamageEffectType effectType in rule.RequiredEffects)
        {
            if (!info.HasEffect(effectType))
            {
                return false;
            }
        }

        return true;
    }

    private static DamageInfo ApplyRule(DamageInfo info, DamageEffectInteractionRule rule)
    {
        return rule.ActionType switch
        {
            DamageEffectInteractionActionType.RemoveRequiredEffects => RemoveRequiredEffects(info, rule),
            DamageEffectInteractionActionType.MultiplyTargetTickDamage => info.MultiplyEffectTickDamage(rule.TargetEffect, rule.Multiplier),
            _ => info
        };
    }

    private static DamageInfo RemoveRequiredEffects(DamageInfo info, DamageEffectInteractionRule rule)
    {
        DamageInfo result = info;

        foreach (DamageEffectType effectType in rule.RequiredEffects)
        {
            result = result.RemoveEffect(effectType);
        }

        return result;
    }
}
