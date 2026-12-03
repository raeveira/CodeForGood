using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class Deal
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
        public string Description { get; set; }
        public DateOnly EstimatedDeadline { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedAt { get; set; }

        public Deal(Guid id, string title, string customer, string description, DateOnly estimatedDeadline, int statusId, DateTime createdAt)
        {
            this.Id = id;
            this.Title = title;
            this.Customer = customer;
            this.Description = description;
            this.EstimatedDeadline = estimatedDeadline;
            this.StatusId = statusId;
            this.CreatedAt = createdAt;
        }
    }
}
