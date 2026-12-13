namespace Academico.Domain.SeedWork;

public abstract class Entity
{
    public int Id { get; protected set; }

    public bool EhTransiente() => Id == default;

    public override bool Equals(object? obj)
    {
        if (obj is not Entity other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (EhTransiente() || other.EhTransiente())
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode()
        => EhTransiente() ? base.GetHashCode() : HashCode.Combine(GetType(), Id);
}
