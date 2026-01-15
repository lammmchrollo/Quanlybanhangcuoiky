using System.Threading.Tasks;
using Entity.Entities;

namespace BLL.Interfaces
{
    public interface IAuthService
    {
        Task<User?> LoginAsync(string username, string password);
        Task EnsureAdminSeedAsync(); // tạo admin nếu chưa có
    }
}
