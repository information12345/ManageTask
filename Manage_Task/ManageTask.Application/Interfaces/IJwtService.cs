using ManageTask.Domain.Entities;

namespace ManageTask.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
