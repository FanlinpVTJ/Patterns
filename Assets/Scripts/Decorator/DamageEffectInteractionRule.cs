using UnityEngine;

[System.Serializable]
public sealed class DamageEffectInteractionRule
{
    [SerializeField] private DamageEffectType[] requiredEffects;
    [SerializeField] private DamageEffectInteractionActionType actionType;
    [SerializeField] private DamageEffectType targetEffect = DamageEffectType.Burning;
    [SerializeField] private float multiplier = 1f;

    public DamageEffectType[] RequiredEffects => requiredEffects;
    public DamageEffectInteractionActionType ActionType => actionType;
    public DamageEffectType TargetEffect => targetEffect;
    public float Multiplier => multiplier;

    public DamageEffectInteractionRule(
        DamageEffectType[] requiredEffects,
        DamageEffectInteractionActionType actionType,
        DamageEffectType targetEffect = DamageEffectType.Burning,
        float multiplier = 1f)
    {
        this.requiredEffects = requiredEffects;
        this.actionType = actionType;
        this.targetEffect = targetEffect;
        this.multiplier = multiplier;
    }
}
