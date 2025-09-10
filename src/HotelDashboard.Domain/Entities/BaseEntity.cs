using System;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Base entity with common properties for all domain entities
    /// Implements Green Computing: Efficient memory layout and minimal overhead
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set; }
        public bool IsActive { get; protected set; } = true;
        
        // Green Computing: Soft delete instead of hard delete to reduce DB fragmentation
        public bool IsDeleted { get; protected set; } = false;
        public DateTime? DeletedAt { get; protected set; }
        
        // Optimistic concurrency control
        public byte[] RowVersion { get; protected set; } = new byte[8];
        
        protected BaseEntity()
        {
            // Protected constructor for EF Core
        }
        
        protected BaseEntity(int id)
        {
            Id = id;
        }
        
        public virtual void MarkAsUpdated()
        {
            UpdatedAt = DateTime.UtcNow;
        }
        
        public virtual void SoftDelete()
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
            IsActive = false;
        }
        
        public virtual void Restore()
        {
            IsDeleted = false;
            DeletedAt = null;
            IsActive = true;
            MarkAsUpdated();
        }
        
        // Override Equals and GetHashCode for proper entity comparison
        public override bool Equals(object? obj)
        {
            if (obj is not BaseEntity other)
                return false;
                
            if (ReferenceEquals(this, other))
                return true;
                
            if (GetType() != other.GetType())
                return false;
                
            if (Id == 0 || other.Id == 0)
                return false;
                
            return Id == other.Id;
        }
        
        public override int GetHashCode()
        {
            return (GetType().ToString() + Id).GetHashCode();
        }
        
        public static bool operator ==(BaseEntity? a, BaseEntity? b)
        {
            if (a is null && b is null)
                return true;
                
            if (a is null || b is null)
                return false;
                
            return a.Equals(b);
        }
        
        public static bool operator !=(BaseEntity? a, BaseEntity? b)
        {
            return !(a == b);
        }
    }
}