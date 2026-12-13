using System.Net;
using System.Net.Http.Json;
using Academico.Domain.DataTransferObject;
using Academico.Domain.Entity;
using Academico.Domain.Interface.HttpClients;

namespace Academico.Infra.Http.HttpClients;

public class UnidadeClient : IUnidadeClient
{
    private readonly HttpClient _httpClient;

    public UnidadeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Unidade?> Obter(int unidadeId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"Unidade/{unidadeId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<UnidadeDto>(cancellationToken);
        return result is null ? null : new Unidade().FromRedeDto(result);
    }
}
