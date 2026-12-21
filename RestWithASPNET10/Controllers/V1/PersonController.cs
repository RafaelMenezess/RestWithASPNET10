using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10.Data.DTO.V1;
using RestWithASPNET10.Hyppermedia.Utils;
using RestWithASPNET10.Services;

namespace RestWithASPNET10.Controllers.V1
{
    [ApiController]
    [Route("api/[controller]/v1")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonServices _personService;
        private readonly ILogger<PersonController> _logger;

        public PersonController(IPersonServices personService, ILogger<PersonController> logger)
        {
            _personService = personService;
            _logger = logger;
        }

        [HttpGet("{sortDirection}/{pageSize}/{page}")]
        [ProducesResponseType(200, Type = typeof(PagedSearchDTO<PersonDTO>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Get([FromQuery] string name, string sortDirection, int pageSize, int page)
        {
            _logger.LogInformation("Fetching persons with pagination");
            return Ok(_personService.FindWithPagedSearch(name, sortDirection, pageSize, page));
        }

        [HttpGet("find-by-name")]
        [ProducesResponseType(200, Type = typeof(List<PersonDTO>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult GetByName([FromQuery] string firstName, [FromQuery] string lastName)
        {
            _logger.LogInformation("Getting persons by name");
            return Ok(_personService.FindByName(firstName, lastName));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(PersonDTO))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Get(long id)
        {
            _logger.LogInformation("Getting person with id: {id}", id);
            var person = _personService.FindById(id);
            if (person == null)
            {
                _logger.LogWarning("Person with id: {id} not found", id);
                return NotFound();
            }
            return Ok(person);
        }

        [HttpPost]
        [ProducesResponseType(200, Type = typeof(PersonDTO))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Post([FromBody] PersonDTO person)
        {
            _logger.LogInformation("Creating new person");
            var createdPerson = _personService.Create(person);
            if (createdPerson == null)
            {
                _logger.LogError("Failed to create person");
                return NotFound();
            }
            return Ok(createdPerson);
        }

        [HttpPut]
        [ProducesResponseType(200, Type = typeof(PersonDTO))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Put([FromBody] PersonDTO person)
        {
            _logger.LogInformation("Updating person with id: {id}", person.Id);
            var updatedPerson = _personService.Update(person);
            if (updatedPerson == null)
            {
                _logger.LogError("Failed to update person with id: {id}", person.Id);
                return NotFound();
            }
            _logger.LogDebug("Person with id: {id} updated successfully", person.Id);
            return Ok(updatedPerson);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(204, Type = typeof(PersonDTO))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Delete(long id)
        {
            _logger.LogInformation("Deleting person with id: {id}", id);
            _personService.Delete(id);
            _logger.LogDebug("Person with id: {id} deleted successfully", id);
            return NoContent();
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(200, Type = typeof(PersonDTO))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Patch(long id)
        {
            _logger.LogInformation("Patching person with id: {id}", id);
            var disabledPerson = _personService.Disable(id);
            if (disabledPerson == null)
            {
                _logger.LogError("Failed to disable person with id: {id}", id);
                return NotFound();
            }
            _logger.LogDebug("Person with id: {id} disabled successfully", id);
            return Ok(disabledPerson);
        }
    }
}
