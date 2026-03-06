using MoodleOps.Contracts.Users;

namespace MoodleOps.Web.Services
{
    public class UsersApiClient
    {
        private readonly HttpClient _httpClient;

        public UsersApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<UserSummaryResponse>> SearchAsync(string query, CancellationToken cancellationToken = default)
        {
            return await _httpClient.GetFromJsonAsync<List<UserSummaryResponse>>(
                $"api/users/search?query={Uri.EscapeDataString(query)}",
                cancellationToken) ?? [];
        }

        public async Task<UserDetailResponse?> GetByIdAsync(int moodleUserId, CancellationToken cancellationToken = default)
        {
            return await _httpClient.GetFromJsonAsync<UserDetailResponse>($"api/users/{moodleUserId}", cancellationToken);
        }
    }
}
