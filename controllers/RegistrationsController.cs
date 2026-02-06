using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediSmart.Api.Data;
using MediSmart.Api.Models;
using MediSmart.Api.Service;

namespace MediSmart.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Registration registration)
        {
            var created = _registrationService.Create(registration);
            return Ok(created);
        }

        // READ ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var records = _registrationService.GetAll();
            return Ok(records);
        }

        // READ BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = _registrationService.GetById(id);
            return Ok(record);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Registration updated)
        {
            var record = _registrationService.Update(id, updated);
            return Ok(record);
        }


        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = _registrationService.Delete(id);
            if (success)
                return NoContent();
            else
                return NotFound();
        }
    }
}
