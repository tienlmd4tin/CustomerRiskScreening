using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Abstractions;

public abstract class Entity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    protected Entity()
    {
    }

    [Column("sys_id")]
    public Guid SysId { get; set; } = Guid.NewGuid();

    [Column("created_date")]
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Column("is_deleted")]
    public Boolean IsDelete { get; set; } = false;

    [Column("deleted_date")]
    public DateTime? DeletedDate { get; set; } = null;

    public IReadOnlyList<IDomainEvent> GetDomainEvents()
    {
        return _domainEvents.ToList();
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
}