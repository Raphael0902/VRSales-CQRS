using MediatR;
using Microsoft.AspNetCore.Mvc;
using StorIA.Analytics.Api.Features.HRM.Queries;
using System.Threading.Tasks;

namespace StorIA.Analytics.Api.Features.HRM
{
    /// <summary>
    /// Provides API endpoints for accessing Human Resource Management (HRM) analytics.
    /// </summary>
    /// <remarks>
    /// This controller exposes endpoints for retrieving headcount and labor cost data.
    /// It delegates the actual processing to the MediatR pipeline.
    /// </remarks>
    [ApiController]
    [Route("api/v1/hrm")]
    public class HrmController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="HrmController"/> class.
        /// </summary>
        /// <param name="mediator">The mediator instance to dispatch queries.</param>
        public HrmController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves headcount statistics based on optional filters.
        /// </summary>
        /// <param name="query">The query parameters including date, department, and location.</param>
        /// <returns>
        /// An <see cref="OkObjectResult"/> containing a list of <see cref="StorIA.Analytics.Api.Models.HRM.HeadcountDto"/>.
        /// </returns>
        /// <response code="200">Returns the requested headcount data.</response>
        [HttpGet("headcount")]
        public async Task<IActionResult> GetHeadcount([FromQuery] GetHeadcountQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves labor cost analysis based on optional filters.
        /// </summary>
        /// <param name="query">The query parameters including period and cost center.</param>
        /// <returns>
        /// An <see cref="OkObjectResult"/> containing a list of <see cref="StorIA.Analytics.Api.Models.HRM.LaborCostDto"/>.
        /// </returns>
        /// <response code="200">Returns the requested labor cost data.</response>
        [HttpGet("labor-cost")]
        public async Task<IActionResult> GetLaborCost([FromQuery] GetLaborCostQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
