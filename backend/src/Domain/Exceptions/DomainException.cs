namespace Aqly.Domain.Exceptions;

// Reserved for truly exceptional/invariant-breaking cases only.
// Expected business failures should use Result<T> + Error instead.
public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
