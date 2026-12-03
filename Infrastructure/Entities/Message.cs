using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class Message
    {
        public Guid Id { get; set; }
        public int RequirementId { get; set; }
        public string Author { get; set; }
        public string Text { get; set; }
        public DateTimeOffset SendAt { get; set; }
        public DateOnly? RequestedDeadline { get; set; }
        public bool? DeadlineAdapted { get; set; }

        public Message(Guid id, int requirementId, string author, string text, DateTimeOffset sendAt, DateOnly? requestedDeadline, bool? deadlineAdapted)
        {
            Id = id;
            RequirementId = requirementId;
            Author = author;
            Text = text;
            SendAt = sendAt;
            RequestedDeadline = requestedDeadline;
            DeadlineAdapted = deadlineAdapted;
        }
    }
}
