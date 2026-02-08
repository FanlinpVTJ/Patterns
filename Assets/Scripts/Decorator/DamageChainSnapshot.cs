using System.Collections.Generic;

public sealed class DamageChainSnapshot
{
    private readonly Dictionary<DamageModifierType, bool> _enabledModifiers;

    public DamageChainSnapshot(Dictionary<DamageModifierType, bool> enabledModifiers)
    {
        _enabledModifiers = new Dictionary<DamageModifierType, bool>(enabledModifiers);
    }

    public bool IsEnabled(DamageModifierType modifier)
    {
        return _enabledModifiers.TryGetValue(modifier, out bool isEnabled) && isEnabled;
    }

    public Dictionary<DamageModifierType, bool> ToDictionary()
    {
        return new Dictionary<DamageModifierType, bool>(_enabledModifiers);
    }
}
