using MediatR;
using Usuario.Application.UseCases.UsuarioUseCase.AddPerfilUsuarioRede;
using Usuario.Application.UseCases.UsuarioUseCase.Save;
using Usuario.Domain.Entity;
using Usuario.Domain.Interface;
using Usuario.Domain.Interface.HttpClients;
using Usuario.Domain.Interface.Repository;
using Usuario.Domain.Interface.Service;
using domain = Usuario.Domain.Entity;

namespace Usuario.Application.UseCases.Save;

public class UsuarioSave : IRequestHandler<UsuarioSaveInput, UsuarioSaveOutput>
{
    private IUsuarioRepository _usuarioRepository;
    private IUnitOfWork _unitOfWork;
    private IMediator _mediator;
    private IAddPerfilUsuarioRedeService _addPerfilUsuarioRedeService;

    public UsuarioSave(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork, IMediator mediator, IAddPerfilUsuarioRedeService addPerfilUsuarioRedeService)
    {
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
        _mediator = mediator;
        _addPerfilUsuarioRedeService = addPerfilUsuarioRedeService;
    }

    public async Task<UsuarioSaveOutput> Handle(UsuarioSaveInput request, CancellationToken cancellationToken)
    {
        domain.Usuario usuario = new(request.nome, request.dataNascimento, request.cpf, request.email, request.senha, request.ehRaiz);
        usuario.SetSalt();
        usuario.SetSenhaCriptografada();

        await _usuarioRepository.Inserir(usuario, cancellationToken);
        if (usuario.ST_RAIZ) await _addPerfilUsuarioRedeService.Executar(new Domain.Entity.PerfilUsuarioRede()
        {
            ID_USUARIO = usuario.Id,
            ID_REDE = request.redeId,
            ID_PERFIL = 1
        }, cancellationToken);
        await _unitOfWork.Commit(cancellationToken);



        UsuarioSaveOutput usuarioSaveOutput = new();
        usuarioSaveOutput.codigo = usuario.Id;
        return usuarioSaveOutput;
    }

}