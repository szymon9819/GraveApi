using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.ValueObjects;
using Api.Features.Orders.CreateOrder;
using Api.Infra;
using Microsoft.Extensions.DependencyInjection;

namespace Api.IntegrationTests.Utils;

public class TestDataHelper
{
    private readonly IServiceProvider _services;

    public TestDataHelper(IServiceProvider services)
    {
        _services = services;
    }

    public async Task<Grave> CreateGraveAsync(
        Guid cemeteryId,
        string? section = null,
        string? row = null,
        string? plotNumber = null,
        GeoLocation? location = null,
        string? bestPhotoUrl = null,
        CancellationToken ct = default)
    {
        using var scope = _services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var grave = new Grave
        {
            Id = Guid.NewGuid(),
            CemeteryId = cemeteryId,
            Section = section ?? "A",
            Row = row ?? "1",
            PlotNumber = plotNumber ?? "1",
            Location = location ?? new GeoLocation(0, 0),
            ApprovalStatus = GraveApprovalStatus.Pending,
            BestPhotoUrl = bestPhotoUrl,
        };

        dbContext.Graves.Add(grave);
        await dbContext.SaveChangesAsync(ct);

        return grave;
    }

    public async Task<Cemetery> CreateCemeteryAsync(
        string name = "Example cemetery",
        Address? address = null,
        GeoLocation? geoLocation = null,
        CancellationToken ct = default)
    {
        using var scope = _services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cemetery = new Cemetery
        {
            Id = Guid.NewGuid(),
            Name = name,
            Address = address ?? new Address
            {
                Country = "PL",
                City = "Olsztyn",
                PostalCode = "11-123",
                Street = "1 maja"
            },
            GeoLocation = geoLocation ?? new GeoLocation(0, 0)
        };

        dbContext.Cemeteries.Add(cemetery);
        await dbContext.SaveChangesAsync(ct);

        return cemetery;
    }

    public async Task<Order> CreateUserOrderAsync(
        Guid userId,
        Guid graveId,
        DateTime requestedAtDateUtc,
        IReadOnlyCollection<OrderItemDto>? items = null,
        string? note = null,
        Guid? contractorId = null,
        CancellationToken ct = default)
    {
        using var scope = _services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var orderId = Guid.NewGuid();

        if (items is null || items.Count == 0)
        {
            items = new List<OrderItemDto> { new OrderItemDto(1, ServiceCode.CleanBasic) };
        }

        var order = new Order
        {
            Id = orderId,
            ClientId = userId,
            GraveId = graveId,
            ContractorId = contractorId,
            RequestedAtDateUtc = requestedAtDateUtc,
            Note = note,
            CreatedAtUtc = DateTime.UtcNow,
            Items = items
                .Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    ServiceCode = i.ServiceCode,
                    Quantity = i.Quantity
                })
                .ToList()
        };

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(ct);

        return order;
    }
}
