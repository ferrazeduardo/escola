using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rede.Application.UseCases.UnidadeUseCase.Create;
using Rede.Application.UseCases.UnidadeUseCase.Get;
using Rede.Application.UseCases.UnidadeUseCase.List;
using Rede.Application.UseCases.UnidadeUseCase.Update;

namespace Rede.Api.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class UnidadeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UnidadeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUnidadeInput input, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(input, cancellationToken);
            return Ok(result);
        }

    
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetUnidadeInput { id = id }, cancellationToken);
            return Ok(result);
        }   

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] ListUnidadeInput input, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(input, cancellationToken);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateUnidadeInput input, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(input, cancellationToken);
            return Ok(result);
        }
    }
}
