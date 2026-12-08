using CodeVault.Application.Dtos.NotebookDtos;

namespace BlazorApp.Services
{
    public class NotebookApiClient(HttpClient httpClient)
    {
        public async Task<IReadOnlyList<NotebookDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await httpClient.GetFromJsonAsync<List<NotebookDto>>(
                "api/Notebooks",
                cancellationToken) ?? [];
        }
    }
}
