using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Template.DTOs;
using Template.Models;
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

        // ------------ Get all Tenants into excel sheet----------------
        // GET: api/Tenants/export
        [Authorize]
        [HttpGet("export")]
        public ActionResult GetAll_Excel()
        {
            _logger.LogInformation("Export all Tenants to Excel");
            try
            {
                IEnumerable<Tenant> tenants = _TenantRepository.GetAll();
                if (tenants == null || !tenants.Any())
                {
                    return NotFound("List not found");
                }

                // Export to excel sheet the tenants
                var stream = new MemoryStream();
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Tenants");

                    // Headers in the excel sheet
                    worksheet.Cell(1, 1).Value = "Id";
                    worksheet.Cell(1, 2).Value = "Name";
                    worksheet.Cell(1, 3).Value = "Phone";
                    worksheet.Cell(1, 4).Value = "Email";
                    worksheet.Cell(1, 5).Value = "CreationDate";
                    worksheet.Cell(1, 6).Value = "Users Id";

                    int row = 2;
                    foreach (var tenant in tenants)
                    {
                        worksheet.Cell(row, 1).Value = tenant.Id;
                        worksheet.Cell(row, 2).Value = tenant.Name;
                        worksheet.Cell(row, 3).Value = tenant.Phone;
                        worksheet.Cell(row, 4).Value = tenant.Email;
                        worksheet.Cell(row, 5).Value = tenant.CreationDate.ToString("yyyy-MM-dd HH:mm:ss");
                        worksheet.Cell(row, 6).Value = string.Join(", ", tenant.Users.Select(u => u.Id));
                        row++;
                    }

                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(
                        stream,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Tenants.xlsx"
                    );
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error exporting tenants to Excel");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------ Get all Tenants by json format ----------------
        // GET: api/Tenants/json
        [Authorize]
        [HttpGet("json")]
        public ActionResult GetAll_Json()
        {
            _logger.LogInformation("Export all Tenants to Excel");
            try
            {
                IEnumerable<Tenant> tenants = _TenantRepository.GetAll();
                if (tenants == null || !tenants.Any())
                {
                    return NotFound("List not found");
                }
                return Ok(tenants);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tenants");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------ Get specific Tenant ----------------
        // GET: api/Tenants/{id}
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            _logger.LogInformation("Get tenant with id={id}", id);
            try
            {
                Tenant tenant = _TenantRepository.GetById(id);
                if (tenant == null)
                {
                    return NotFound($"Id {id} not found");
                }
                return Ok(tenant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tenant with id {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------ Add Tenant ----------------
        // POST: api/Tenants
        [Authorize]
        [HttpPost]
        public ActionResult Add(TenantDto tenantDto)
        {
            _logger.LogInformation("Add new Tenant");
            try
            {
                _TenantRepository.Add(tenantDto);
                return Created();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new tenant");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------ Update Tenant ------------
        // route: "api/Tenant
        [Authorize]
        [HttpPut]
        public ActionResult UpdateTenant(int id, TenantDto tenant)
        {
            _logger.LogInformation("Update Tenant with id: {id}", id);
            try
            {
                if (!_TenantRepository.Update(id, tenant)) return NotFound();
                return Ok("User updated");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tenant with id {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------ Delete Tenant ------------
        // route: "api/Tenants
        [Authorize]
        [HttpDelete()]
        public ActionResult DeleteTenant(int id)
        {
            _logger.LogInformation("Delete Tenant with id: {id}", id);
            try
            {
                if (!_TenantRepository.Delete(id)) return NotFound();
                return Ok("User updated");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tenant with id {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
