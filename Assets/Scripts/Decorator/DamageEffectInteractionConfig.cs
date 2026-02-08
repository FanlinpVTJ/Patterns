using UnityEngine;

[CreateAssetMenu(
    fileName = "DamageEffectInteractionConfig",
    menuName = "Decorator/Damage Effect Interaction Config")]
public sealed class DamageEffectInteractionConfig : ScriptableObject
{
    [SerializeField] private DamageEffectInteractionRule[] rules;

    public DamageEffectInteractionRule[] Rules => rules;
}
