using System.Text.Json.Serialization;
using ClinicApi.Data;
using ClinicApi.Services;
using ClinicApi.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ClinicStore>();
builder.Services.AddSingleton<ClinicService>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapControllers();
app.Run();
