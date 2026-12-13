using System.Net;
using System.Net.Http.Json;
using Usuario.Domain.DataTransferObject;
using Usuario.Domain.Entity;
using Usuario.Domain.Interface.HttpClients;

namespace Usuario.Infra.Http.HttpClients;

public class RedeClient : IRedeClient
{
    private readonly HttpClient _httpClient;

    public RedeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Rede?> ObterRede(int id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"Rede/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<RedeDto>(cancellationToken);
        return result is null ? null : new Rede().FromRedeDto(result);
    }
}
