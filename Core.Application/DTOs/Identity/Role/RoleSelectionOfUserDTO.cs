using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.DTOs.Identity.Role
{
    public class RoleSelectionOfUserDTO
    {
        public RoleSelectionOfUserDTO(string userId, List<RoleSelectionDTO> roleSelectionDTOs)
        {
            UserId = userId;
            roleSelections = roleSelectionDTOs;
        }

        public RoleSelectionOfUserDTO()
        {
            roleSelections = new List<RoleSelectionDTO>();
        }

        public string UserId { get; set; }
        public string? UserName { get; set; }
        public List<RoleSelectionDTO>? roleSelections { get; set; }
    }
}
