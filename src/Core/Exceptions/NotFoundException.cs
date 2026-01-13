namespace ScalableProjectSeed.Core.Exceptions;

/// <summary>
/// Exception thrown when an entity is not found
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, Guid id) 
        : base($"{entityName} with ID '{id}' was not found.")
    {
    }

    public NotFoundException(string message) : base(message)
    {
    }
}
