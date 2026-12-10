using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Common.Exceptions;
using TourCore.Domain.Avia.Entities;
using TourCore.Domain.Bus.Entities;
using TourCore.Domain.Railway.Entities;
using TourCore.Domain.Transfers.Entities;
using TourCore.Domain.Transportation.Entities;
using TourCore.Domain.Seating.Entities;
using TourCore.Domain.Finance.Entities;
using TourCore.Domain.Services.Entities;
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
            if (exception.Entries.Any(entry => entry.Entity is HotelCategory))
                throw new ConflictException("Категория отеля уже изменена другим пользователем. Обновите данные и повторите попытку.", "hotel_category_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is RoomCategory))
                throw new ConflictException("Категория номера уже изменена другим пользователем. Обновите данные и повторите попытку.", "room_category_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is RoomType))
                throw new ConflictException("Тип номера уже изменён другим пользователем. Обновите данные и повторите попытку.", "room_type_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is MealType))
                throw new ConflictException("Тип питания уже изменён другим пользователем. Обновите данные и повторите попытку.", "meal_type_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is AccommodationType))
                throw new ConflictException("Тип размещения уже изменён другим пользователем. Обновите данные и повторите попытку.", "accommodation_type_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is AccommodationPlacementRule))
                throw new ConflictException("Правило размещения уже изменено другим пользователем. Обновите данные и повторите попытку.", "accommodation_placement_rule_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is AirClass))
                throw new ConflictException("Класс обслуживания уже изменён другим пользователем. Обновите данные и повторите попытку.", "air_class_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is Aircraft))
                throw new ConflictException("Воздушное судно уже изменено другим пользователем. Обновите данные и повторите попытку.", "aircraft_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is Airline))
                throw new ConflictException("Авиакомпания уже изменена другим пользователем. Обновите данные и повторите попытку.", "airline_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is Airport))
                throw new ConflictException("Аэропорт уже изменён другим пользователем. Обновите данные и повторите попытку.", "airport_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is Charter))
                throw new ConflictException("Чартер уже изменён другим пользователем. Обновите данные и повторите попытку.", "charter_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is CharterSeason))
                throw new ConflictException("Сезон чартера уже изменён другим пользователем. Обновите данные и повторите попытку.", "charter_season_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is BusTransfer))
                throw new ConflictException("Автобусный переезд уже изменён другим пользователем. Обновите данные и повторите попытку.", "bus_transfer_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is BusTransferPoint))
                throw new ConflictException("Точка автобусного переезда уже изменена другим пользователем. Обновите данные и повторите попытку.", "bus_transfer_point_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is BusSchedule))
                throw new ConflictException("Расписание автобусного переезда уже изменено другим пользователем. Обновите данные и повторите попытку.", "bus_schedule_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is RailwayTransfer))
                throw new ConflictException("Железнодорожный переезд уже изменён другим пользователем. Обновите данные и повторите попытку.", "railway_transfer_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is TrainSchedule))
                throw new ConflictException("Расписание железнодорожного переезда уже изменено другим пользователем. Обновите данные и повторите попытку.", "train_schedule_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is Transfer))
                throw new ConflictException("Трансфер уже изменён другим пользователем. Обновите данные и повторите попытку.", "transfer_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is TransferDirection))
                throw new ConflictException("Направление трансфера уже изменено другим пользователем. Обновите данные и повторите попытку.", "transfer_direction_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is Transport))
                throw new ConflictException("Транспорт уже изменён другим пользователем. Обновите данные и повторите попытку.", "transport_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is VehiclePlan))
                throw new ConflictException("Схема транспорта уже изменена другим пользователем. Обновите данные и повторите попытку.", "vehicle_plan_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is SeatingCell))
                throw new ConflictException("Ячейка схемы размещения уже изменена другим пользователем. Обновите данные и повторите попытку.", "seating_cell_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is Rate))
                throw new ConflictException("Валюта уже изменена другим пользователем. Обновите данные и повторите попытку.", "rate_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is RealCourse))
                throw new ConflictException("Курс валют уже изменён другим пользователем. Обновите данные и повторите попытку.", "real_course_revision_conflict");
            if (exception.Entries.Any(entry => entry.Entity is ServiceType))
                throw new ConflictException("Тип услуги уже изменён другим пользователем. Обновите данные и повторите попытку.", "service_type_revision_conflict");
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
