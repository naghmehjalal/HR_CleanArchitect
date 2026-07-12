using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.DTOs.Identity.Role
{
    public class RoleSelectionDTO
    {
        public required string RoleName { get; set; } = default!;
        public bool IsSelected { get; set; }
    }
}
