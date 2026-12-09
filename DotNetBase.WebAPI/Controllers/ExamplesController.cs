using DotNetBase.Application.Features.Examples.Commands.CreateExample;
using DotNetBase.Application.Features.Examples.Commands.DeleteExample;
using DotNetBase.Application.Features.Examples.Commands.UpdateExample;
using DotNetBase.Application.Features.Examples.Queries.GetAllExamples;
using DotNetBase.Application.Features.Examples.Queries.GetExampleById;
using DotNetBase.Domain.Models.Examples;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DotNetBase.WebAPI.Controllers
{
    // Placeholder CRUD controller. Add [SysAuthorize(AuthRole.Admin)] etc. to protect endpoints.
    [Route("api/examples")]
    [ApiController]
    public class ExamplesController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public ValueTask<ExampleResponse[]> GetAll(CancellationToken cancellationToken)
            => sender.Send(new GetAllExamplesQuery(), cancellationToken);

        [HttpGet("{id:int}")]
        public ValueTask<ExampleResponse> GetById(int id, CancellationToken cancellationToken)
            => sender.Send(new GetExampleByIdQuery(id), cancellationToken);

        [HttpPost]
        public async Task<ActionResult<ExampleResponse>> Create([FromBody] CreateExampleRequest request, CancellationToken cancellationToken)
        {
            var created = await sender.Send(new CreateExampleCommand(request), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public ValueTask<ExampleResponse> Update(int id, [FromBody] UpdateExampleRequest request, CancellationToken cancellationToken)
            => sender.Send(new UpdateExampleCommand(id, request), cancellationToken);

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await sender.Send(new DeleteExampleCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
