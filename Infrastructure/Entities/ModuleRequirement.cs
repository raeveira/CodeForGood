using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class ModuleRequirement
    {
        public Guid Id { get; set; }
        public int ModuleId { get; set; }
        public int RequirementId { get; set; }

        public ModuleRequirement(Guid id, int moduleId, int requirementId)
        {
            Id = id;
            ModuleId = moduleId;
            RequirementId = requirementId;
        }
    }
}
