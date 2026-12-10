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

    public async Task DeleteNotebookAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await httpClient.DeleteAsync(
            $"api/Notebooks/{id}",
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task<NotebookGetByIdDto> UpdateNotebookAsync( 
        Guid id, 
        UpdateNotebookDto updateNotebookDto,
        CancellationToken cancellationToken)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"api/Notebooks/{id}",
            updateNotebookDto,
            cancellationToken) ?? throw new InvalidOperationException($"Notebook with ID {id} not found.");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<NotebookGetByIdDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException($"Failed to update notebook with ID {id}.");
    }

    public async Task<CreateNotebookDto> CreateNotebookAsync(CreateNotebookDto createNotebookDto, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync(
            $"api/Notebooks",
            createNotebookDto,
            cancellationToken
            );

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CreateNotebookDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException($"Failed to create notebook.");
    }
}
