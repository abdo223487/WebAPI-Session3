using ClinicManagement.Contexts;
using ClinicManagement.Exceptions;
using ClinicManagement.Profiles;
using ClinicManagement.Repositories.Classes;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace ClinicManagement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services
            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
            //builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();

            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateAppointmentDtoValidator>();

            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IPatientService, PatientService>();

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();
            #endregion

            #region Middlewares
            var app = builder.Build();
            await app.MigrateAndSeedAsync();

            app.UseExceptionHandler();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}
