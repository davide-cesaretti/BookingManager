using System;
using System.Collections.Generic;
using System.Text;

namespace Virus.SharedKernel
{
    public abstract class Entity
    {
        public Guid Id { get; set; }

        private readonly List<IDomainEvent> _domainEvents = new();

        protected Entity()
        {
            Id = Guid.NewGuid();
        }

        protected Entity(Guid id)
        {
            Id = id;
        }

        protected void Raise(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearEvents() => _domainEvents.Clear();
    }
}
