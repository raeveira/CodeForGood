using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class Module
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ComplexityId { get; set; }

        public Module(Guid id, string name, int? complexityId)
        {
            Id = id;
            Name = name;
            ComplexityId = complexityId;
        }
    }
}
