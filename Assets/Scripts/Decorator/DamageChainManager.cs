using System.Collections.Generic;

public sealed class DamageChainManager
{
    private static readonly DamageModifierType[] BuildOrder =
    {
        DamageModifierType.CriticalHit,
        DamageModifierType.Rage,
        DamageModifierType.Fire,
        DamageModifierType.Ice,
        DamageModifierType.Poison,
        DamageModifierType.Vulnerability,
        DamageModifierType.Area,
        DamageModifierType.Periodic
    };

    private readonly Dictionary<DamageModifierType, bool> _enabledModifiers = new();
    private readonly Stack<DamageChainSnapshot> _undoHistory = new();
    private readonly Stack<DamageChainSnapshot> _redoHistory = new();

    public DamageChainManager()
    {
        foreach (DamageModifierType modifier in BuildOrder)
        {
            _enabledModifiers[modifier] = false;
        }
    }

    public void SetEnabled(DamageModifierType modifier, bool enabled)
    {
        bool currentValue = IsEnabled(modifier);
        if (currentValue == enabled)
        {
            return;
        }

        SaveForUndo();
        _enabledModifiers[modifier] = enabled;
        _redoHistory.Clear();
    }

    public bool IsEnabled(DamageModifierType modifier)
    {
        return _enabledModifiers.TryGetValue(modifier, out bool enabled) && enabled;
    }

    public bool Undo()
    {
        if (_undoHistory.Count == 0)
        {
            return false;
        }

        _redoHistory.Push(CreateSnapshot());
        Restore(_undoHistory.Pop());
        return true;
    }

    public bool Redo()
    {
        if (_redoHistory.Count == 0)
        {
            return false;
        }

        _undoHistory.Push(CreateSnapshot());
        Restore(_redoHistory.Pop());
        return true;
    }

    public IDamageSource BuildDamageSource(float baseDamage)
    {
        IDamageSource damageSource = new BasicDamageSource(baseDamage);

        foreach (DamageModifierType modifier in BuildOrder)
        {
            if (!IsEnabled(modifier))
            {
                continue;
            }

            damageSource = Wrap(damageSource, modifier);
        }

        return damageSource;
    }

    private void SaveForUndo()
    {
        _undoHistory.Push(CreateSnapshot());
    }

    private DamageChainSnapshot CreateSnapshot()
    {
        return new DamageChainSnapshot(_enabledModifiers);
    }

    private void Restore(DamageChainSnapshot snapshot)
    {
        Dictionary<DamageModifierType, bool> restored = snapshot.ToDictionary();
        _enabledModifiers.Clear();

        foreach (KeyValuePair<DamageModifierType, bool> pair in restored)
        {
            _enabledModifiers[pair.Key] = pair.Value;
        }
    }

    private static IDamageSource Wrap(IDamageSource damageSource, DamageModifierType modifier)
    {
        return modifier switch
        {
            DamageModifierType.CriticalHit => new CriticalHitDamageDecorator(damageSource),
            DamageModifierType.Rage => new RageDamageDecorator(damageSource),
            DamageModifierType.Fire => new FireDamageDecorator(damageSource),
            DamageModifierType.Ice => new IceDamageDecorator(damageSource),
            DamageModifierType.Poison => new PoisonDamageDecorator(damageSource),
            DamageModifierType.Vulnerability => new VulnerabilityDamageDecorator(damageSource),
            DamageModifierType.Area => new AreaDamageDecorator(damageSource),
            DamageModifierType.Periodic => new PeriodicDamageDecorator(damageSource),
            _ => damageSource
        };
    }
}
