using System;
using Usuario.Application.UseCases.UsuarioUseCase.AddPerfilUsuarioRede;
using Usuario.Domain.Interface;
using Usuario.Domain.Interface.HttpClients;
using Usuario.Domain.Interface.Repository;
using Usuario.Domain.Exception;
using Usuario.Domain.Entity;
using Usuario.Domain.Interface.Service;

namespace Usuario.Application.Service;

public class AddPerfilUsuarioRedeService : IAddPerfilUsuarioRedeService
{
    private IPerilUsuarioRedeRepository _perfilUsuarioRedeRespository;
    private IUsuarioRepository _usuarioRepository;
    private IRedeClient _redeClient;
    private IPerfilRepository _perfilRepository;
    public AddPerfilUsuarioRedeService(
      IPerilUsuarioRedeRepository perfilUsuarioRedeRespository,
      IUsuarioRepository usuarioRepository,
      IRedeClient redeClient,
      IPerfilRepository perfilRepository)
    {
        _perfilUsuarioRedeRespository = perfilUsuarioRedeRespository;
        _usuarioRepository = usuarioRepository;
        _redeClient = redeClient;
        _perfilRepository = perfilRepository;
    }
    public async Task Executar(PerfilUsuarioRede request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.Obter(x => x.Id == request.ID_USUARIO);
        NotFoundException.IsNull(usuario, "Usuario não encontrado");

        var rede = await _redeClient.ObterRede(request.ID_REDE);
        NotFoundException.IsNull(rede, "Rede não encontrada");

        var perfil = await _perfilRepository.Obter(x => x.Id == request.ID_PERFIL);
        NotFoundException.IsNull(perfil, "Perfil não encontrado");


        usuario.AddPerfilUsuarioRede(rede.Id, perfil.Id);
        await _perfilUsuarioRedeRespository.Inserir(usuario.perfilUsuarioRedes.First(), cancellationToken);
    }
}
