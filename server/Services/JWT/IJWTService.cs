using Svoi.API.Models;

namespace Svoi.API.Services.JWT {
    public interface IJWTService {
        string GenerateToken(User user);
    }
}
