using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Usuario.Application.UseCases.UsuarioUseCase.AddPerfilUsuarioRede;
using Usuario.Application.UseCases.UsuarioUseCase.Listar;
using Usuario.Application.UseCases.UsuarioUseCase.Obter;
using Usuario.Application.UseCases.UsuarioUseCase.Save;
using Usuario.Application.UseCases.UsuarioUseCase.Update;

namespace Usuario.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private IMediator _mediator;

        public UsuarioController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obter([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new ObterInput { id = id }, cancellationToken);
            return Ok(response);
        }

        [HttpGet("cpf/{cpf}")]
        public async Task<IActionResult> ObterPorCpf([FromRoute] string cpf, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new ObterInput { cpf = cpf }, cancellationToken);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] ListarInput listar, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(listar, cancellationToken);
            return Ok(response);
        }


        [HttpPost("vincular/perfil")]
        public async Task<IActionResult> AddPerfilUsuarioRede([FromBody] AddPerfilUsuarioRedeInput addPerfilUsuarioRedeInput)
        {
            var response = await _mediator.Send(addPerfilUsuarioRedeInput);
            return Ok(response);
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateUsuarioInput updateUsuarioInput)
        {
            var response = await _mediator.Send(updateUsuarioInput);
            return Ok(response);
        }

    }
}
