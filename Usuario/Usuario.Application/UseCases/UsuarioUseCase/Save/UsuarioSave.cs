using MediatR;
using Usuario.Application.UseCases.UsuarioUseCase.Save;
using Usuario.Domain.Interface;
using Usuario.Domain.Interface.Repository;
using Usuario.Domain.Interface.Service;
using domain = Usuario.Domain.Entity;

namespace Usuario.Application.UseCases.Save;

public class UsuarioSave : IRequestHandler<UsuarioSaveInput, UsuarioSaveOutput>
{
    private const int PerfilAdministradorId = 1;

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAddPerfilUsuarioRedeService _addPerfilUsuarioRedeService;

    public UsuarioSave(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork, IAddPerfilUsuarioRedeService addPerfilUsuarioRedeService)
    {
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
        _addPerfilUsuarioRedeService = addPerfilUsuarioRedeService;
    }

    public async Task<UsuarioSaveOutput> Handle(UsuarioSaveInput request, CancellationToken cancellationToken)
    {
        domain.Usuario usuario = new(request.nome, request.dataNascimento, request.cpf, request.email, request.senha, request.ehRaiz);
        usuario.SetSenhaCriptografada();

        if (usuario.ST_RAIZ)
            await _addPerfilUsuarioRedeService.Executar(usuario, request.redeId, PerfilAdministradorId, cancellationToken);

        await _usuarioRepository.Inserir(usuario, cancellationToken);
        await _unitOfWork.Commit(cancellationToken);

        return new UsuarioSaveOutput { codigo = usuario.Id };
    }
}
