namespace TaskManagement.Domain.Common;

public interface IAuditable
{
    DateTime CreatedAt { get; set; }
}
