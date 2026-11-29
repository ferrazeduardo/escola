using MediatR;
using Usuario.Domain.Interface;
using Usuario.Domain.Interface.Service;


namespace Usuario.Application.UseCases.UsuarioUseCase.AddPerfilUsuarioRede;

public class AddPerfilUsuarioRede : IRequestHandler<AddPerfilUsuarioRedeInput, AddPerfilUsuarioRedeOutput>
{
    private IUnitOfWork _unitOfWork;
    private IAddPerfilUsuarioRedeService _addPerfilUsuarioRedeService;

    public AddPerfilUsuarioRede(IUnitOfWork unitOfWork, IAddPerfilUsuarioRedeService addPerfilUsuarioRedeService)
    {
        _unitOfWork = unitOfWork;
        _addPerfilUsuarioRedeService = addPerfilUsuarioRedeService;
    }

    public async Task<AddPerfilUsuarioRedeOutput> Handle(AddPerfilUsuarioRedeInput request, CancellationToken cancellationToken)
    {
        await _addPerfilUsuarioRedeService.Executar(new Domain.Entity.PerfilUsuarioRede()
        {
            ID_USUARIO = request.usuarioId,
            ID_REDE = request.redeId,
            ID_PERFIL = request.perfilId
        }, cancellationToken);
        await _unitOfWork.Commit(cancellationToken);

        return new AddPerfilUsuarioRedeOutput();
    }
}
