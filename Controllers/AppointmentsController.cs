using ClinicApi.Dtos;
using ClinicApi.Models;
using ClinicApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers;

[Route("api/appointments")]
public class AppointmentsController(ClinicService clinic) : ApiController
{
    [HttpGet]
    public ActionResult<List<Appointment>> Search([FromQuery] int? doctorId, [FromQuery] DateOnly? date) =>
        clinic.SearchAppointments(doctorId, date);

    [HttpGet("{id:int}")]
    public ActionResult<Appointment> Get(int id) =>
        clinic.GetAppointment(id) is { } appointment ? appointment : NotFound();

    [HttpPost]
    public async Task<ActionResult<Appointment>> Book(CreateAppointmentDto dto, IValidator<CreateAppointmentDto> validator)
    {
        if (await Validate(validator, dto) is { } invalid) return invalid;

        var result = clinic.Book(dto);
        return result.Error == Error.None
            ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPost("{id:int}/cancel")]
    public IActionResult Cancel(int id) => Change(id, AppointmentStatus.Cancelled);

    [HttpPost("{id:int}/complete")]
    public IActionResult Complete(int id) => Change(id, AppointmentStatus.Completed);

    private IActionResult Change(int id, AppointmentStatus status)
    {
        var result = clinic.ChangeStatus(id, status);
        return result.Error == Error.None ? NoContent() : Failure(result);
    }
}
