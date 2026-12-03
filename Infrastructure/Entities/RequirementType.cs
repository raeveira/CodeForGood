using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class RequirementType
    {
        public int Id { get; set; }
        public string Type { get; set; }

        public RequirementType(int id, string type)
        {
            this.Id = id;
            this.Type = type;
        }
    }
}
