using LibrarySystem.Application.Common;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Entities;
using Microsoft.Extensions.Options;

namespace LibrarySystem.Application.Services;

public sealed class SettingsService : ISettingsService
{
    private readonly IUnitOfWork _uow;
    private readonly LibraryOptions _options;

    public SettingsService(IUnitOfWork uow, IOptions<LibraryOptions> options)
    {
        _uow = uow;
        _options = options.Value;
    }

    public async Task<LibrarySettings> GetCurrentSettingsAsync(CancellationToken ct = default)
    {
        var list = await _uow.Settings.GetAllAsync(ct);
        var dbSettings = list.FirstOrDefault();
        if (dbSettings is not null)
        {
            return dbSettings;
        }

        return new LibrarySettings
        {
            LoanPeriodDays = _options.LoanPeriodDays > 0 ? _options.LoanPeriodDays : 14,
            FinePerDay = _options.FinePerDay >= 0 ? _options.FinePerDay : 5.00m,
            ReservationExpiryDays = _options.ReservationExpiryDays > 0 ? _options.ReservationExpiryDays : 3
        };
    }
}
