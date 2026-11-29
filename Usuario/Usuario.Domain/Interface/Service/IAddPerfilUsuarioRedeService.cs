using System;
using Usuario.Domain.Entity;

namespace Usuario.Domain.Interface.Service;

public interface IAddPerfilUsuarioRedeService
{
    Task Executar(PerfilUsuarioRede request, CancellationToken cancellationToken);
}   
