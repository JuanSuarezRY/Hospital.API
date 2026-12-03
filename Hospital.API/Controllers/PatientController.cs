using Hospital.Application.Features.Patients;
using Hospital.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly PatientService _patientService;

        public PatientController(PatientService patientService)
        {
            _patientService = patientService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _patientService.GetAllPatientsAsync();
            return Ok(patients);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Patient patient)
        {
            var nuevoId = await _patientService.RegisterPatientAsync(patient);
            return CreatedAtAction(nameof(GetType), new { id = nuevoId }, new { Id = nuevoId });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Patient patient)
        {
            var updated = await _patientService.UpdatePatientAsync(id, patient);

            if (updated is null)
                return NotFound($"No se encontró el paciente con ID {id} para actualizar.");

            return NoContent();
        }
    }
}
