using Domain.Abstractions;
using MediatR;

namespace Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IPublisher _publisher; // Inject IPublisher vào đây

    public UnitOfWork(ApplicationDbContext dbContext, IPublisher publisher)
    {
        _dbContext = dbContext;
        _publisher = publisher;
    }

    public void Dispose()
    {
        _dbContext.Dispose(); // Đảm bảo dispose DbContext khi UnitOfWork bị dispose
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Lấy các domain events trước khi lưu
        var domainEvents = _dbContext.ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                var events = entity.GetDomainEvents();
                entity.ClearDomainEvents(); // Xóa events sau khi lấy
                return events;
            })
            .ToList();

        var result = await _dbContext.SaveChangesAsync(cancellationToken); // Lưu thay đổi vào DB

        // Publish các domain events sau khi đã lưu DB thành công
        foreach (var domainEvent in domainEvents)
        {
            await _publisher.Publish(domainEvent, cancellationToken);
        }

        return result;
    }
}
