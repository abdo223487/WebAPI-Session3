using ClinicApi.Dtos;
using ClinicApi.Models;
using ClinicApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers;

[Route("api/clinics")]
public class ClinicsController(ClinicService clinic) : ApiController
{
    [HttpGet("{id:int}")]
    public ActionResult<Clinic> Get(int id) =>
        clinic.GetClinic(id) is { } found ? found : NotFound();

    [HttpPost]
    public async Task<ActionResult<Clinic>> Create(CreateClinicDto dto, IValidator<CreateClinicDto> validator)
    {
        if (await Validate(validator, dto) is { } invalid) return invalid;

        var result = clinic.AddClinic(dto.Name);
        return result.Error == Error.None
            ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPost("{id:int}/activate")]
    public IActionResult Activate(int id) => SetStatus(id, true);

    [HttpPost("{id:int}/deactivate")]
    public IActionResult Deactivate(int id) => SetStatus(id, false);

    private IActionResult SetStatus(int id, bool isActive)
    {
        var result = clinic.SetClinicStatus(id, isActive);
        return result.Error == Error.None ? NoContent() : Failure(result);
    }
}
