using Application;
using Application.Deals;
using Infrastructure.Data;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using AppDeal = Application.Deals.Deal;
using InfraDeal = Infrastructure.Entities.Deal;

namespace Infrastructure.Repositories
{
    internal class DealRepository
    {
        private readonly CodeForGoodContext _codeForGoodContext;
        public DealRepository(CodeForGoodContext codeForGoodContext)
        {
            _codeForGoodContext = codeForGoodContext;
        }

        public async Task<IReadOnlyList<AppDeal>> GetAll()
        {
            List<InfraDeal> infraDeals = await _codeForGoodContext.Deals.ToListAsync();

            List<AppDeal> appDeals = new List<AppDeal>();

            foreach (InfraDeal infra in infraDeals)
            {
                EDealStatus dealStatus = (EDealStatus)infra.StatusId;
                appDeals.Add(AppDeal.CreateFromDb(infra.Id, infra.Title, infra.Customer, infra.Description, infra.EstimatedDeadline, dealStatus, infra.CreatedAt));
            }

            IReadOnlyList<AppDeal> deals = appDeals;
            return deals;
        }

        public async Task<AppDeal?> GetById(Guid id)
        {
            InfraDeal? infraDeal = await _codeForGoodContext.Deals.Where(u => u.Id == id).FirstOrDefaultAsync();

            if (infraDeal == null)
                return null;

            EDealStatus dealStatus = (EDealStatus)infraDeal.StatusId;
            return AppDeal.CreateFromDb(infraDeal.Id, infraDeal.Title, infraDeal.Customer, infraDeal.Description, infraDeal.EstimatedDeadline, dealStatus, infraDeal.CreatedAt);
        }

        public async Task Add(AppDeal appDeal)
        {
            int dealStatusId = (int)appDeal.Status;
            InfraDeal infraDeal = new InfraDeal(appDeal.Id, appDeal.Title, appDeal.Customer, appDeal.Description, appDeal.EstimatedDeadline, dealStatusId, appDeal.CreatedAt);

            await _codeForGoodContext.Deals.AddAsync(infraDeal);
            await _codeForGoodContext.SaveChangesAsync();
        }

        public async Task Update(AppDeal appDeal)
        {
            int dealStatusId = (int)appDeal.Status;
            InfraDeal infraDeal = new InfraDeal(appDeal.Id, appDeal.Title, appDeal.Customer, appDeal.Description, appDeal.EstimatedDeadline, dealStatusId, appDeal.CreatedAt);

            _codeForGoodContext.Deals.Update(infraDeal);
            await _codeForGoodContext.SaveChangesAsync();
        }

        public async Task Remove(AppDeal appDeal)
        {
            var infraDeal = await _codeForGoodContext.Deals.FirstOrDefaultAsync(d => d.Id == appDeal.Id);

            if (infraDeal == null)
                throw new Exception("Deal not found");

            _codeForGoodContext.Deals.Remove(infraDeal);
            await _codeForGoodContext.SaveChangesAsync();
        }
    }
}
