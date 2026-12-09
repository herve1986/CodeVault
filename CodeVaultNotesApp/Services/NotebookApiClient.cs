using CodeVault.Application.Dtos.NotebookDtos;

namespace BlazorApp.Services;

public class NotebookApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<NotebookDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<NotebookDto>>(
            "api/Notebooks",
            cancellationToken) ?? [];
    }

    public async Task<NotebookGetByIdDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<NotebookGetByIdDto>(
            $"api/Notebooks/{id}",
            cancellationToken) ?? throw new InvalidOperationException($"Notebook with ID {id} not found.");
    }
}
