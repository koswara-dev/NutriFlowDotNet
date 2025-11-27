using Microsoft.EntityFrameworkCore;
using NutriFlow.Data;
using NutriFlow.Dtos;

namespace NutriFlow.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly AppDbContext _db;

        public StatisticsService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<int> CountAllUsersAsync()
        {
            return await _db.Users.CountAsync();
        }

        public async Task<int> CountUsersByActiveAsync(bool isActive)
        {
            return await _db.Users.CountAsync(u => u.IsActive == isActive);
        }

        public async Task<StatisticsResponse> GetUserStatisticsAsync()
        {
            var total = await _db.Users.CountAsync();
            var active = await _db.Users.CountAsync(u => u.IsActive);
            var inactive = total - active;
            return new StatisticsResponse
            {
                TotalUsers = total,
                TotalActive = active,
                TotalInactive = inactive
            };
        }
    }
}
