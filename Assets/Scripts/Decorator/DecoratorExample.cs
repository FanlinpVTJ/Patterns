using UnityEngine;

public class DecoratorExample : MonoBehaviour
{
    [SerializeField] private float baseDamage = 40f;
    private DamageChainManager _chainManager;

    private void Start()
    {
        _chainManager = new DamageChainManager();

        PrintDamage("Initial");

        _chainManager.SetEnabled(DamageModifierType.CriticalHit, true);
        PrintDamage("Critical enabled");

        _chainManager.SetEnabled(DamageModifierType.Fire, true);
        PrintDamage("Fire enabled");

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
        DamageInfo info = damageSource.GetDamageInfo();
        Debug.Log(
            $"Stage: {stage} | Base: {baseDamage:F1} | Direct: {info.DirectDamage:F1} | " +
            $"Area: {info.AreaDamage:F1} | Radius: {info.AreaRadius:F1}m | " +
            $"DoT: {info.DamagePerTick:F1}/tick for {info.DotDuration:F1}s every {info.DotTickInterval:F1}s");
    }
}
