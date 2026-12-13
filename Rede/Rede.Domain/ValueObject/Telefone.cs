namespace Rede.Domain.ValueObject;

public class Telefone : SeedWork.ValueObject
{
    public Telefone(string NR_TELEFONE)
    {
        this.NR_TELEFONE = NR_TELEFONE;
    }

    public Telefone()
    {
    }

    public string NR_TELEFONE { get; }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return NR_TELEFONE;
    }
}
