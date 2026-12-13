using Academico.Domain.Interface.HttpClients;
using Academico.Infra.Http.HttpClients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Academico.Infra.Http.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfraHttp(this IServiceCollection service, IConfiguration configuration)
    {
        var dominioRede = configuration["Api:Dominio:Rede"]
            ?? throw new InvalidOperationException("Configuração 'Api:Dominio:Rede' não encontrada");

        service.AddHttpClient<IUnidadeClient, UnidadeClient>(client =>
        {
            client.BaseAddress = new Uri(dominioRede);
            client.Timeout = TimeSpan.FromSeconds(10);
        });
        return service;
    }
}
