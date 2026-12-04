using Application.Deals;
using Application.Requirements;
using Infrastructure.Data;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using AppRequirement = Application.Requirements.Requirement;
using InfraRequirement = Infrastructure.Entities.Requirement;

namespace Infrastructure.Repositories
{
    internal class RequirementRepository
    {
        private readonly CodeForGoodContext _codeForGoodContext;
        public RequirementRepository(CodeForGoodContext codeForGoodContext)
        {
            _codeForGoodContext = codeForGoodContext;
        }

        private AppRequirement ConvertToAppRequirement(InfraRequirement infra, List<Guid> moduleIds)
        {
            ERequirementType type = (ERequirementType)infra.TypeId;
            ERequirementPriority priority = (ERequirementPriority)infra.PriorityId;

            return AppRequirement.Create(infra.DealId, infra.Title, infra.Description, type, priority, moduleIds);
        }

        private async Task<List<Guid>> GetModuleIds(Guid infraId)
        {
            List<Guid> moduleIds = new List<Guid>();

            List<ModuleRequirement> moduleRequirements = await _codeForGoodContext.ModuleRequirements.Where(mr => mr.RequirementId == infraId).ToListAsync();

            foreach (ModuleRequirement moduleRequirement in moduleRequirements)
            {
                moduleIds.Add(moduleRequirement.ModuleId);
            }

            return moduleIds;
        }

        private InfraRequirement ConvertToInfraRequirement(AppRequirement appRequirement)
        {
            int typeId = (int)appRequirement.Type;
            int priorityId = (int)appRequirement.Priority;

            return new InfraRequirement(appRequirement.Id, appRequirement.DealId, appRequirement.Title, appRequirement.Description, typeId, priorityId, appRequirement.Deadline);
        }



        // public methods

        public async Task<IReadOnlyList<AppRequirement>> GetAll()
        {
            List<InfraRequirement> infraRequirements = await _codeForGoodContext.Requirements.ToListAsync();

            List<AppRequirement> appRequirements = new List<AppRequirement>();

            foreach (InfraRequirement infraRequirement in infraRequirements)
            {
                appRequirements.Add(ConvertToAppRequirement(infraRequirement, await GetModuleIds(infraRequirement.Id)));
            }

            IReadOnlyList<AppRequirement> requirements = appRequirements;

            return requirements;
        }

        public async Task<IReadOnlyList<AppRequirement>> GetByDealId(Guid dealId)
        {
            List<InfraRequirement> infraRequirements = await _codeForGoodContext.Requirements.Where(d => d.DealId == dealId).ToListAsync();

            List<AppRequirement> appRequirements = new List<AppRequirement>();

            foreach (InfraRequirement infraRequirement in infraRequirements)
            {
                appRequirements.Add(ConvertToAppRequirement(infraRequirement, await GetModuleIds(infraRequirement.Id)));
            }

            IReadOnlyList<AppRequirement> requirements = appRequirements;

            return requirements;
        }

        public async Task<AppRequirement?> GetById(Guid id)
        {
            InfraRequirement? infraRequirement = await _codeForGoodContext.Requirements.Where(d => d.Id == id).FirstOrDefaultAsync();

            if (infraRequirement == null)
                return null;

            return ConvertToAppRequirement(infraRequirement, await GetModuleIds(infraRequirement.Id));
        }

        public async Task Add(AppRequirement appRequirement)
        {
            InfraRequirement infraRequirement = ConvertToInfraRequirement(appRequirement);

            await _codeForGoodContext.Requirements.AddAsync(infraRequirement);
            await _codeForGoodContext.SaveChangesAsync();
        }

        public async Task Update(AppRequirement appRequirement)
        {
            if (appRequirement is null)
                throw new ArgumentNullException(nameof(appRequirement));

            InfraRequirement? existingRequirement = await _codeForGoodContext.Requirements.Where(er => er.Id == appRequirement.Id).FirstOrDefaultAsync();

            if (existingRequirement is null)
                throw new InvalidOperationException($"Requirement with ID {appRequirement.Id} not found.");

            existingRequirement.Title = appRequirement.Title;
            existingRequirement.Description = appRequirement.Description;
            existingRequirement.TypeId = (int)appRequirement.Type;
            existingRequirement.PriorityId = (int)appRequirement.Priority;

            List<ModuleRequirement> existingModuleRequirements = await _codeForGoodContext.ModuleRequirements.Where(mr => mr.RequirementId == appRequirement.Id).ToListAsync();

            _codeForGoodContext.ModuleRequirements.RemoveRange(existingModuleRequirements);

            foreach (Guid moduleId in appRequirement.ModuleIds)
            {
                _codeForGoodContext.ModuleRequirements.Add(new ModuleRequirement(Guid.NewGuid(), appRequirement.Id, moduleId));
            }
            
            await _codeForGoodContext.SaveChangesAsync();
        }

        public async Task Remove(AppRequirement appRequirement)
        {
            var infraRequirement = await _codeForGoodContext.Deals.FirstOrDefaultAsync(d => d.Id == appRequirement.Id);

            if (infraRequirement == null)
                throw new Exception(nameof(appRequirement));

            _codeForGoodContext.Deals.Remove(infraRequirement);
            await _codeForGoodContext.SaveChangesAsync();
        }
    }  
}
