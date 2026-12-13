using MediatR;
using Usuario.Domain.Exception;
using Usuario.Domain.Interface;
using Usuario.Domain.Interface.Repository;
using Usuario.Domain.Interface.Service;

namespace Usuario.Application.UseCases.UsuarioUseCase.AddPerfilUsuarioRede;

public class AddPerfilUsuarioRede : IRequestHandler<AddPerfilUsuarioRedeInput, AddPerfilUsuarioRedeOutput>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IAddPerfilUsuarioRedeService _addPerfilUsuarioRedeService;

    public AddPerfilUsuarioRede(IUnitOfWork unitOfWork, IUsuarioRepository usuarioRepository, IAddPerfilUsuarioRedeService addPerfilUsuarioRedeService)
    {
        _unitOfWork = unitOfWork;
        _usuarioRepository = usuarioRepository;
        _addPerfilUsuarioRedeService = addPerfilUsuarioRedeService;
    }

    public async Task<AddPerfilUsuarioRedeOutput> Handle(AddPerfilUsuarioRedeInput request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.Obter(x => x.Id == request.usuarioId);
        NotFoundException.IsNull(usuario, "Usuario não encontrado");

        await _addPerfilUsuarioRedeService.Executar(usuario, request.redeId, request.perfilId, cancellationToken);
        await _unitOfWork.Commit(cancellationToken);

        return new AddPerfilUsuarioRedeOutput();
    }
}
