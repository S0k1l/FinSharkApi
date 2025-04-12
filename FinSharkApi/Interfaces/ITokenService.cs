using FinSharkApi.Models;

namespace FinSharkApi.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
