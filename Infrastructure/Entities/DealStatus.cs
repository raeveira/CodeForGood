using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities;

public class DealStatus
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;

    public DealStatus(int id, string status)
    {
        this.Id = id;
        this.Status = status;
    }
}