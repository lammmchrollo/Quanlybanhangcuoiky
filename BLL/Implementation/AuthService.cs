using System;
using System.Linq;
using System.Threading.Tasks;
using BLL.Interfaces;
using BLL.Security;
using DAL.Interfaces;
using Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace BLL.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;

        public AuthService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            username = (username ?? "").Trim();

            if (username.Length == 0 || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await _uow.Db.Users
                .FirstOrDefaultAsync(x => x.Username == username && x.IsActive);

            if (user == null) return null;

            bool ok = PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt);
            return ok ? user : null;
        }

        // Seed tài khoản admin/admin123 khi chạy lần đầu (basic)
        public async Task EnsureAdminSeedAsync()
        {
            bool hasAny = await _uow.Db.Users.AnyAsync();
            if (hasAny) return;

            var (hash, salt) = PasswordHasher.HashPassword("lam123");

            var admin = new User
            {
                Username = "phamtunglam",
                PasswordHash = hash,
                PasswordSalt = salt,
                IsActive = true
            };

            await _uow.Db.Users.AddAsync(admin);
            await _uow.SaveChangesAsync();
        }
    }
}
