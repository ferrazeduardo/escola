using Rede.Domain.SeedWork;
using Rede.Domain.Validation;

namespace Rede.Domain.Entity;

public class Rede : AggregateRoot
{
    public Rede(string razaoSocial, string nrCnpj)
    {
        RZ_SOCIAL = razaoSocial?.Trim() ?? string.Empty;
        NR_CNPJ = ApenasDigitos(nrCnpj);
        DH_REGISTRO = DateTime.UtcNow;
        Validar();
        Ativar();
    }

    protected Rede()
    {
    }

    public string RZ_SOCIAL { get; private set; } = string.Empty;
    public string NR_CNPJ { get; private set; } = string.Empty;
    public DateTime DH_REGISTRO { get; private set; }
    public bool ST_REDE { get; private set; }

    public void Update(string razaoSocial)
    {
        RZ_SOCIAL = razaoSocial?.Trim() ?? string.Empty;
        Validar();
    }

    public void Ativar()
    {
        ST_REDE = true;
    }

    public void Desativar()
    {
        ST_REDE = false;
    }

    private void Validar()
    {
        ValidadorDeRegra.Novo()
            .Quando(string.IsNullOrWhiteSpace(RZ_SOCIAL), "Razão social não pode ser nula ou vazia")
            .Quando(RZ_SOCIAL.Length > 200, "Razão social não pode ter mais de 200 caracteres")
            .Quando(CnpjValido(NR_CNPJ) is false, "CNPJ inválido")
            .DispararExcecaoSeExistir();
    }

    private static string ApenasDigitos(string? valor)
        => new string((valor ?? string.Empty).Where(char.IsDigit).ToArray());

    private static bool CnpjValido(string cnpj)
    {
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1)
            return false;

        int[] pesos1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] pesos2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        return cnpj[12] - '0' == CalcularDigito(cnpj, pesos1)
            && cnpj[13] - '0' == CalcularDigito(cnpj, pesos2);
    }

    private static int CalcularDigito(string cnpj, int[] pesos)
    {
        var soma = 0;
        for (var i = 0; i < pesos.Length; i++)
            soma += (cnpj[i] - '0') * pesos[i];

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
