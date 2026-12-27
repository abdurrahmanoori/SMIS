using Microsoft.EntityFrameworkCore;
using SMIS.Application.Common.Response;
using SMIS.Application.DTO.UnitOfMeasures;
using SMIS.Application.Services;
using SMIS.Domain.Entities;
using SMIS.Domain.ValueObjects;

namespace SMIS.Application.Features.UnitOfMeasures.Commands;

/// <summary>
/// Business mutations shared by direct online commands and offline sync commands.
/// </summary>
internal static class UnitOfMeasureCommandRules
{
    public static async Task<Result<UnitOfMeasureDto>?> CheckDuplicateAsync(
        IApplicationDbContext db,
        string id,
        string name,
        string? symbol,
        CancellationToken cancellationToken)
    {
        string normalizedName = UnitName.Create(name);
        string? normalizedSymbol = UnitSymbol.Create(symbol);
        var active = db.UnitOfMeasures.IgnoreQueryFilters()
            .Where(unit => !unit.IsDeleted && unit.Id != id);

        if (await active.AnyAsync(unit => unit.Name == normalizedName, cancellationToken))
            return Result<UnitOfMeasureDto>.Conflict("unit_of_measure.duplicate_name",
                "An active unit of measurement with this name already exists.", nameof(UnitOfMeasure.Name));

        if (normalizedSymbol is not null &&
            await active.AnyAsync(unit => unit.Symbol == normalizedSymbol, cancellationToken))
            return Result<UnitOfMeasureDto>.Conflict("unit_of_measure.duplicate_symbol",
                "An active unit of measurement with this symbol already exists.", nameof(UnitOfMeasure.Symbol));

        return null;
    }

    public static UnitOfMeasure Create(
        string name,
        string? symbol,
        string? description
    ) =>
        UnitOfMeasure.Create(name, symbol, description);

    public static void Apply(
        UnitOfMeasure unit,
        string name,
        string? symbol,
        string? description
    )
    {
        unit.SetName(name);
        unit.SetSymbol(symbol);
        unit.SetDescription(description);
    }
}