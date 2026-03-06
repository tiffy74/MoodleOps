using MoodleOps.Contracts.Common;
using MoodleOps.Contracts.Enrolments;

namespace MoodleOps.Web.Services
{
    public class EnrolmentsApiClient
    {
        private readonly HttpClient _httpClient;

        public EnrolmentsApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResultResponse?> ManageAsync(ManageEnrolmentRequest request, CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("api/enrolments/manage", request, cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ApiResultResponse>(cancellationToken: cancellationToken);
        }
    }
}
