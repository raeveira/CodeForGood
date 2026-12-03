using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class RequirementPriority
    {
        public int Id { get; set; }
        public string Priority { get; set; }

        public RequirementPriority(int id, string priority)
        {
            this.Id = id;
            this.Priority = priority;
        }
    }
}
