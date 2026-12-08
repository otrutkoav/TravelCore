using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Common.Exceptions;
using TourCore.Domain.Tours;
using TourCore.Domain.Hotels.Entities;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly TourCoreDbContext _context;
    public UnitOfWork(TourCoreDbContext context) => _context = context;
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            if (exception.Entries.Any(entry => entry.Entity is Tour))
                throw new ConflictException(
                    "Тур уже изменён другим пользователем. Обновите данные и повторите попытку.",
                    "tour_revision_conflict"
                );
            if (exception.Entries.Any(entry => entry.Entity is Hotel))
                throw new ConflictException(
                    "Отель уже изменён другим пользователем. Обновите данные и повторите попытку.",
                    "hotel_revision_conflict"
                );
            if (exception.Entries.Any(entry => entry.Entity is Country))
                throw new ConflictException(
                    "Страна уже изменена другим пользователем. Обновите данные и повторите попытку.",
                    "country_revision_conflict"
                );
            if (exception.Entries.Any(entry => entry.Entity is Region))
                throw new ConflictException(
                    "Регион уже изменён другим пользователем. Обновите данные и повторите попытку.",
                    "region_revision_conflict"
                );
            if (exception.Entries.Any(entry => entry.Entity is City))
                throw new ConflictException(
                    "Город уже изменён другим пользователем. Обновите данные и повторите попытку.",
                    "city_revision_conflict"
                );
            if (exception.Entries.Any(entry => entry.Entity is Resort))
                throw new ConflictException(
                    "Курорт уже изменён другим пользователем. Обновите данные и повторите попытку.",
                    "resort_revision_conflict"
                );
            throw new ConflictException(
                "Данные уже изменены другим пользователем. Обновите их и повторите попытку.",
                "concurrency_conflict"
            );
        }
    }
}
