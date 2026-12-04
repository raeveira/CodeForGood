using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class Requirement
    {
        public Guid Id { get; set; }
        public Guid DealId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int TypeId { get; set; }
        public int PriorityId { get; set; }
        public DateOnly? Deadline { get; set; }

        public Requirement(Guid id, Guid dealId, string title, string description, int typeId, int priorityId, DateOnly? deadline)
        {
            Id = id;
            DealId = dealId;
            Title = title;
            Description = description;
            TypeId = typeId;
            PriorityId = priorityId;
            Deadline = deadline;
        }
    }
}
