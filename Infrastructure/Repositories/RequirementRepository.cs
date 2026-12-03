using Application;
using Application.Deals;
using Infrastructure.Data;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using AppMessage = Application.Messages.Message;
using InfraMessage = Infrastructure.Entities.Message;

namespace Infrastructure.Repositories
{
    internal class RequirementRepository
    {
        private readonly CodeForGoodContext _codeForGoodContext;
        public RequirementRepository(CodeForGoodContext codeForGoodContext)
        {
            _codeForGoodContext = codeForGoodContext;
        }










        /*
        IReadOnlyList<Requirement> GetAll();
        IReadOnlyList<Requirement> GetByDealId(Guid dealId);
        Requirement? GetById(Guid requirementId);
        void Add(Requirement requirement);
        void Update(Requirement requirement);
        void Remove(Requirement requirement);
        */
    }
}
