using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class Admin
{
    public decimal AdminId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public DateTime? CreatedAt { get; set; }
}
