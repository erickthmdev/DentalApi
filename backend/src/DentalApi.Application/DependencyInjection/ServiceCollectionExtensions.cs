using AutoMapper;
using DentalApi.Application.Mappings;
using DentalApi.Application.Services.Implementations;
using DentalApi.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace DentalApi.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IProcedureService, ProcedureService>();
        services.AddScoped<IFinancialService, FinancialService>();
        services.AddScoped<IOdontogramService, OdontogramService>();

        services.AddAutoMapper(typeof(MappingProfile).Assembly);

        return services;
    }
}
