using Microsoft.EntityFrameworkCore;
using NutriFlow.Data;
using NutriFlow.Dtos;
using NutriFlow.Exceptions;
using NutriFlow.Models;

namespace NutriFlow.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<UserResponse> CreateAsync(UserRequest request)
        {
            var user = new User
            {
                Username = request.Username,
                FullName = request.FullName,
                Email = request.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<UserResponse> UpdateAsync(int id, UserRequest request)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) throw new ResourceNotFoundException($"User with id {id} not found");

            user.Username = request.Username;
            user.FullName = request.FullName;
            user.Email = request.Email;
            // keep IsActive and CreatedAt unchanged

            _db.Users.Update(user);
            await _db.SaveChangesAsync();

            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _db.Users.FindAsync(id);
            if (e == null) throw new ResourceNotFoundException($"User with id {id} not found");
            _db.Users.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<UserResponse>> GetAllAsync()
        {
            return await _db.Users.AsNoTracking()
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<UserResponse> GetByIdAsync(int id)
        {
            var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (u == null) throw new ResourceNotFoundException($"User with id {id} not found");
            return new UserResponse
            {
                Id = u.Id,
                Username = u.Username,
                FullName = u.FullName,
                Email = u.Email,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            };
        }
    }
}
