using Microsoft.AspNetCore.Mvc;
using Template.DTOs;
using Template.Models;
using Template.Repositories;
using Template.Repositories.Interfaces;

namespace Template.Controllers
{
    [Route("api/[controller]")] // Define the URL path - [controller] replaced by the controller name without "Controller", e.g api/Users
    [ApiController] // Make this class as an API controller
    public class TenantController : ControllerBase
    {
        private readonly ITenantRepository _TenantRepository;
        private readonly ILogger<TenantController> _logger;

        // Construtor of TenantController
        // Dependencies of ITenantRepository and ILogger<TenantController> are injected by the ASP.NET DI Container 
        public TenantController(ITenantRepository TenantRepository, ILogger<TenantController> logger)
        {
            _TenantRepository = TenantRepository;
            _logger = logger;
        }

        // ------------ Get all Tenants ----------------
        // GET: api/Tenants
        [HttpGet]
        public ActionResult GetAll()
        {
            _logger.LogInformation("Get all Tenants");
            IEnumerable<Tenant> list = _TenantRepository.GetAll();
            if (list == null)
            {
                return NotFound("List not found");
            }
            return Ok(list);
        }

        // ------------ Get specific Tenant ----------------
        // GET: api/Tenants/{id}
        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            _logger.LogInformation("Get tenant with id={id}", id);
            Tenant tenant = _TenantRepository.GetById(id);
            if (tenant == null)
            {
                return NotFound($"Id {id} not found");
            }
            return Ok(tenant);
        }

        // ------------ Add Tenant ----------------
        // POST: api/Tenants
        [HttpPost]
        public ActionResult Add(TenantDto tenantDto)
        {
            _logger.LogInformation("Add new Tenant");
            _TenantRepository.Add(tenantDto);
            return Created();
        }

        // ------------ Update Tenant ------------
        // route: "api/Tenant
        [HttpPut]
        public ActionResult UpdateTenant(int id, TenantDto tenant)
        {
            _logger.LogInformation("Update Tenant with id: {id}", id);
            if (!_TenantRepository.Update(id, tenant)) return NotFound();
            return Ok("User updated");
        }

        // ------------ Delete Tenant ------------
        // route: "api/Tenants
        [HttpDelete()]
        public ActionResult DeleteTenant(int id)
        {
            _logger.LogInformation("Delete Tenant with id: {id}", id);
            if (!_TenantRepository.Delete(id)) return NotFound();
            return Ok("User updated");
        }
    }
}
