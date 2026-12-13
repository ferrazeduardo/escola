using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Usuario.Domain.Interface.HttpClients;
using Usuario.Infra.Http.HttpClients;

namespace Usuario.Infra.Http.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfraHttp(this IServiceCollection services, IConfiguration configuration)
    {
        var dominioRede = configuration["Api:Dominio:Rede"]
            ?? throw new InvalidOperationException("Configuração 'Api:Dominio:Rede' não encontrada");

        services.AddHttpClient<IRedeClient, RedeClient>(client =>
        {
            client.BaseAddress = new Uri(dominioRede);
            client.Timeout = TimeSpan.FromSeconds(10);
        });
        return services;
    }
}
