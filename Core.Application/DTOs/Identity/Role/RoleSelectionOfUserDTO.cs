using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.DTOs.Identity.Role
{
    public class RoleSelectionOfUserDTO
    {
        public RoleSelectionOfUserDTO(Guid userId, List<RoleSelectionDTO> roleSelectionDTOs)
        {
            UserId = userId;
            roleSelections = roleSelectionDTOs;
        }

        public RoleSelectionOfUserDTO()
        {
            roleSelections = new List<RoleSelectionDTO>();
        }

        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public List<RoleSelectionDTO>? roleSelections { get; set; }
    }
}
