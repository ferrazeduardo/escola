using domain = Usuario.Domain.Entity;

namespace Usuario.Domain.Interface.Service;

public interface IAddPerfilUsuarioRedeService
{
    Task Executar(domain.Usuario usuario, int redeId, int perfilId, CancellationToken cancellationToken);
}
