using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class ModuleRequirement
    {
        public Guid Id { get; set; }
        public Guid ModuleId { get; set; }
        public Guid RequirementId { get; set; }

        public ModuleRequirement(Guid id, Guid moduleId, Guid requirementId)
        {
            Id = id;
            ModuleId = moduleId;
            RequirementId = requirementId;
        }
    }
}
