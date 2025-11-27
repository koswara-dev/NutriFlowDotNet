namespace NutriFlow.Services
{
    public interface IStatisticsService
    {
        Task<int> CountAllUsersAsync();
        Task<int> CountUsersByActiveAsync(bool isActive);
        Task<NutriFlow.Dtos.StatisticsResponse> GetUserStatisticsAsync();
    }
}
