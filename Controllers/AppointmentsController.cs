using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;
        private readonly IValidator<CreateAppointmentDto> _validator;

        public AppointmentsController(IAppointmentService service, IValidator<CreateAppointmentDto> validator)
        {
            _service = service;
            _validator = validator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> Search(
            [FromQuery] int? doctorId, [FromQuery] DateOnly? date, CancellationToken ct)
        {
            return Ok(await _service.SearchAsync(doctorId, date, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct)
        {
            var appointment = await _service.GetByIdAsync(id, ct);
            return appointment is null ? NotFound() : Ok(appointment);
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto, CancellationToken ct)
        {
            var result = await _validator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return BadRequest(new ValidationProblemDetails(result.ToDictionary()));

            var appointment = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            return await _service.CancelAsync(id, ct) ? NoContent() : NotFound();
        }

        [HttpPost("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id, CancellationToken ct)
        {
            return await _service.CompleteAsync(id, ct) ? NoContent() : NotFound();
        }

        // GET /api/patients/{id}/appointments
        [HttpGet("/api/patients/{patientId:int}/appointments")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> PatientHistory(int patientId, CancellationToken ct)
        {
            var history = await _service.GetPatientHistoryAsync(patientId, ct);
            return history is null ? NotFound() : Ok(history);
        }
    }
}
