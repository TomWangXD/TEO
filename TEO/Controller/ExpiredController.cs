using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace TEO.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ExpiredController : ControllerBase
    {
        private readonly TEORepository _repo;
        private readonly ILogger<ExpiredController> _logger;
        public ExpiredController(TEORepository repo, ILogger<ExpiredController> logger)
        {
            _repo = repo;
            _logger = logger;
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Authorize(Roles = "Domain Users")]
        public async Task<ActionResult<bool>> SetExpired([FromBody] string Gkey)
        {
            bool success = false;
            Guid ParsedKey = Guid.Empty;
            Guid.TryParse(Gkey, out ParsedKey);
            if (!ParsedKey.Equals(Guid.Empty))
            {
                try
                {
                    TEOForm? teo = await _repo.Get(ParsedKey);
                    if (teo is not null)
                    {
                        teo.Status = Statuses.CLOSED;
                        teo = await _repo.Update(teo);
                    }
                    else
                    {
                        _logger.LogError($"Tried to set status of TEO {Gkey} to {Statuses.CLOSED}. TEO not found!");
                    }
                    success = true;

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.StackTrace);
                    return StatusCode(500, $"Unable to set status of {Gkey}");
                }
            }
           
            return success;
        }
    }
}
