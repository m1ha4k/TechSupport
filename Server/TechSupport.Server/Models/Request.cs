using System;
using System.Collections.Generic;

namespace TechSupport.Server.Models;

public partial class Request
{
    public int Id { get; set; }

    public uint EquipmentId { get; set; }

    public int UserId { get; set; }

    public int? AdminId { get; set; }

    public int StatusId { get; set; }

    public int? AiConsultationId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? Result { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public virtual User? Admin { get; set; }

    public virtual AiConsultation? AiConsultation { get; set; }

    public virtual RequestStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
