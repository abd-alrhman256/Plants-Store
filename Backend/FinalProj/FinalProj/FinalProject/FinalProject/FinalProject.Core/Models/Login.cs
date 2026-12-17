using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Models
{

    public partial class Login
    {
        public decimal LoginId { get; set; }

        public string Username { get; set; } = null!;

        public string Password { get; set; } = null!;

        public decimal? RoleId { get; set; }

        public virtual Role? Role { get; set; }
    }

}
