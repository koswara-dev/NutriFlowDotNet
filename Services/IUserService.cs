using NutriFlow.Dtos;
using NutriFlow.Models;

namespace NutriFlow.Services
{
    public interface IUserService
    {
        Task<List<UserResponse>> GetAllAsync();
        Task<UserResponse> GetByIdAsync(int id);
        Task<UserResponse> CreateAsync(UserRequest request);
        Task<UserResponse> UpdateAsync(int id, UserRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
