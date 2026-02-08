public sealed class DamageEffectInteractionRule
{
    public DamageEffectType[] RequiredEffects { get; }
    public DamageEffectInteractionActionType ActionType { get; }
    public DamageEffectType TargetEffect { get; }
    public float Multiplier { get; }

    public DamageEffectInteractionRule(
        DamageEffectType[] requiredEffects,
        DamageEffectInteractionActionType actionType,
        DamageEffectType targetEffect = DamageEffectType.Burning,
        float multiplier = 1f)
    {
        RequiredEffects = requiredEffects;
        ActionType = actionType;
        TargetEffect = targetEffect;
        Multiplier = multiplier;
    }
}
