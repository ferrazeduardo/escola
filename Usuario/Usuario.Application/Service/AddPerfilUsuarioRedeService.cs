using Usuario.Domain.Exception;
using Usuario.Domain.Interface.HttpClients;
using Usuario.Domain.Interface.Repository;
using Usuario.Domain.Interface.Service;
using domain = Usuario.Domain.Entity;

namespace Usuario.Application.Service;

public class AddPerfilUsuarioRedeService : IAddPerfilUsuarioRedeService
{
    private readonly IRedeClient _redeClient;
    private readonly IPerfilRepository _perfilRepository;

    public AddPerfilUsuarioRedeService(IRedeClient redeClient, IPerfilRepository perfilRepository)
    {
        _redeClient = redeClient;
        _perfilRepository = perfilRepository;
    }

    public async Task Executar(domain.Usuario usuario, int redeId, int perfilId, CancellationToken cancellationToken)
    {
        var rede = await _redeClient.ObterRede(redeId, cancellationToken);
        NotFoundException.IsNull(rede, "Rede não encontrada");

        var perfil = await _perfilRepository.Obter(x => x.Id == perfilId);
        NotFoundException.IsNull(perfil, "Perfil não encontrado");

        usuario.AddPerfilUsuarioRede(rede!.Id, perfil.Id);
    }
}
