using ClinicApi.Dtos;
using ClinicApi.Models;
using ClinicApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers;

[Route("api/doctors")]
public class DoctorsController(ClinicService clinic) : ApiController
{
    [HttpGet]
    public ActionResult<List<Doctor>> GetAll() => clinic.GetDoctors();

    [HttpGet("{id:int}")]
    public ActionResult<Doctor> Get(int id) =>
        clinic.GetDoctor(id) is { } doctor ? doctor : NotFound();

    [HttpPost]
    public async Task<ActionResult<Doctor>> Create(CreateDoctorDto dto, IValidator<CreateDoctorDto> validator)
    {
        if (await Validate(validator, dto) is { } invalid) return invalid;

        var result = clinic.AddDoctor(dto);
        return result.Error == Error.None
            ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var result = clinic.DeleteDoctor(id);
        return result.Error == Error.None ? NoContent() : Failure(result);
    }
}
