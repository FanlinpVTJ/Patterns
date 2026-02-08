using UnityEngine;
using System.Linq;

public class DecoratorExample : MonoBehaviour
{
    [SerializeField] private float baseDamage = 40f;
    [SerializeField] private DamageEffectInteractionConfig interactionConfig;
    private DamageChainManager _chainManager;

    private void Start()
    {
        _chainManager = new DamageChainManager();

        PrintDamage("Initial");

        _chainManager.SetEnabled(DamageModifierType.CriticalHit, true);
        PrintDamage("Critical enabled");

        _chainManager.SetEnabled(DamageModifierType.Fire, true);
        PrintDamage("Fire enabled");

        _chainManager.SetEnabled(DamageModifierType.Ice, true);
        PrintDamage("Ice enabled (burning should be neutralized)");

        _chainManager.SetEnabled(DamageModifierType.Rage, true);
        PrintDamage("Rage enabled");

        _chainManager.SetEnabled(DamageModifierType.Poison, true);
        PrintDamage("Poison enabled");

        _chainManager.SetEnabled(DamageModifierType.Vulnerability, true);
        PrintDamage("Vulnerability enabled");

        _chainManager.SetEnabled(DamageModifierType.Area, true);
        PrintDamage("Area enabled");

        _chainManager.SetEnabled(DamageModifierType.Periodic, true);
        PrintDamage("Periodic enabled");

        _chainManager.SetEnabled(DamageModifierType.CriticalHit, false);
        PrintDamage("Critical disabled");

        if (_chainManager.Undo())
        {
            PrintDamage("Undo");
        }

        if (_chainManager.Redo())
        {
            PrintDamage("Redo");
        }
    }

    private void PrintDamage(string stage)
    {
        IDamageSource damageSource = _chainManager.BuildDamageSource(baseDamage);
        DamageInfo info = DamageEffectInteractionResolver.Resolve(damageSource.GetDamageInfo(), interactionConfig);
        string effects = info.Effects.Count == 0
            ? "none"
            : string.Join(
                ", ",
                info.Effects.Select(effect =>
                    $"{effect.Type}({effect.DamagePerTick:F1}/t, {effect.Duration:F1}s, {effect.TickInterval:F1}s)"));

        Debug.Log(
            $"Stage: {stage} | Base: {baseDamage:F1} | Direct: {info.DirectDamage:F1} | " +
            $"Area: {info.AreaDamage:F1} | Radius: {info.AreaRadius:F1}m | " +
            $"Effects: {effects}");
    }
}
