using Core.Application.DTOs.Identity.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.IServices.SecurityManager
{
    public interface IAuthenticationService
    {
        public Task<Result<UserDTO>> RegisterAsync(RegisterDTO register, CancellationToken cancellationToken);

    }
}
