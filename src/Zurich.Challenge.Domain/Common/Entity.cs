using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Domain.Common
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
    }
}
