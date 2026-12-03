using Microsoft.EntityFrameworkCore;
using Infrastructure.Entities;
using InfraDeal = Infrastructure.Entities.Deal;

namespace Infrastructure.Data
{
    public class CodeForGoodContext : DbContext
    {
        public CodeForGoodContext(
           DbContextOptions<CodeForGoodContext> options)
           : base(options)
        {
        }

        public DbSet<InfraDeal> Deals { get; set; }
        public DbSet<DealStatus> DealStatuses { get; set; }

        public DbSet<Module> Modules { get; set; }
        public DbSet<ModuleComplexity> ModuleComplexities { get; set; }

        public DbSet<Requirement> Requirements { get; set; }
        public DbSet<RequirementType> RequirementTypes { get; set; }
        public DbSet<RequirementPriority> RequirementPriorities { get; set; }

        public DbSet<ModuleRequirement> ModuleRequirements { get; set; }
        public DbSet<Message> Messages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
    }
}
