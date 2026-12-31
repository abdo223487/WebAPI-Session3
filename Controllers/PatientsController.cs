using ClinicApi.Dtos;
using ClinicApi.Models;
using ClinicApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers;

[Route("api/patients")]
public class PatientsController(ClinicService clinic) : ApiController
{
    [HttpGet]
    public ActionResult<List<Patient>> GetAll() => clinic.GetPatients();

    [HttpGet("{id:int}")]
    public ActionResult<Patient> Get(int id) =>
        clinic.GetPatient(id) is { } patient ? patient : NotFound();

    [HttpPost]
    public async Task<ActionResult<Patient>> Create(CreatePatientDto dto, IValidator<CreatePatientDto> validator)
    {
        if (await Validate(validator, dto) is { } invalid) return invalid;

        var result = clinic.AddPatient(dto);
        return result.Error == Error.None
            ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpGet("{id:int}/appointments")]
    public ActionResult<List<Appointment>> GetAppointments(int id)
    {
        var result = clinic.GetPatientHistory(id);
        return result.Error == Error.None ? result.Value! : Failure(result);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var result = clinic.DeletePatient(id);
        return result.Error == Error.None ? NoContent() : Failure(result);
    }
}
