using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rede.Application.UseCases.RedeUseCase.AddSalaUnidade;
using Rede.Application.UseCases.RedeUseCase.AddUnidade;
using Rede.Application.UseCases.RedeUseCase.Obter;
using Rede.Application.UseCases.RedeUseCase.Save;

namespace Rede.Api.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class RedeController : ControllerBase
    {
        private IMediator _mediator;

        public RedeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SaveRedeInput saveRedeInput, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(saveRedeInput, cancellationToken);
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obter([FromRoute] int id, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new ObterRedeInput { id = id }, cancellationToken);
            return Ok(response);
        }

        [HttpPost("vincular")]
        public async Task<IActionResult> AddUnidade([FromBody] AddUnidadeInput addUnidadeInput, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(addUnidadeInput, cancellationToken);
            return Ok(response);
        }

        [HttpPost("vincular/sala/unidade")]
        public async Task<IActionResult> AddSalaUnidade([FromBody] AddSalaUnidadeInput addSalaUnidadeInput,CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(addSalaUnidadeInput, cancellationToken);
            return Ok(response);
        }
    }
}
