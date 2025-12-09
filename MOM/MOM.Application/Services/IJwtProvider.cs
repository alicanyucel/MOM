using MOM.Application.Features.Auth.Login;
using MOM.Domain.Entities;

namespace MOM.Application.Services
{
    public interface IJwtProvider
    {
        Task<LoginCommandResponse> CreateToken(AppUser user);
    }
}
