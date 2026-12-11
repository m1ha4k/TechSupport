using System;
using System.Collections.Generic;

namespace TechSupport.Server.Models;

public partial class AiConsultation
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Problem { get; set; } = null!;

    public string Recommendations { get; set; } = null!;

    public string? AttemptedActions { get; set; }

    public bool IsSolved { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Request? Request { get; set; }

    public virtual User User { get; set; } = null!;
}
