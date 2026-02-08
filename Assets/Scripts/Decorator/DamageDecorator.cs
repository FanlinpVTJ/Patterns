public abstract class DamageDecorator : IDamageSource
{
    protected readonly IDamageSource WrappedDamageSource;

    protected DamageDecorator(IDamageSource wrappedDamageSource)
    {
        WrappedDamageSource = wrappedDamageSource;
    }

    public virtual DamageInfo GetDamageInfo()
    {
        return WrappedDamageSource.GetDamageInfo();
    }
}
