using System;
using System.Collections.Generic;
using System.Text;

namespace Virus.SharedKernel
{
    public interface IDomainEvent
    {
        DateTime OccurredOnUtc { get; }
    }

    public abstract class DomainEvent : IDomainEvent
    {
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
    }
}
