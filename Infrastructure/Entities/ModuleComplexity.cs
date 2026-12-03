using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class ModuleComplexity
    {
        public int Id { get; set; }
        public string Complexity { get; set; }

        public ModuleComplexity(int id, string complexity)
        {
            this.Id = id;
            this.Complexity = complexity;
        }
    }
}
