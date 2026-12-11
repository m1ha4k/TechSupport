using System;
using System.Collections.Generic;

namespace TechSupport.Server.Models;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public virtual ICollection<AiConsultation> AiConsultations { get; set; } = new List<AiConsultation>();

    public virtual ICollection<Request> RequestAdmins { get; set; } = new List<Request>();

    public virtual ICollection<Request> RequestUsers { get; set; } = new List<Request>();

    public virtual Role Role { get; set; } = null!;
}
