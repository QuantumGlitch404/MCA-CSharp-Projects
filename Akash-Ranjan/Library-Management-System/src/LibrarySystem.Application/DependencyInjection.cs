using FluentValidation;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IFineCalculator, FineCalculator>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddScoped<IFineService, FineService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
