using CodeVault.Application.Dtos.NoteDtos;

namespace BlazorApp.Services;

public class NoteApiClient(HttpClient httpClient)
{
    public async Task<NoteDto> CreateNoteAsync(
        CreateNoteDto createNoteDto,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "api/Note",
            createNoteDto,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<NoteDto>(
            cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "Impossible de récupérer la note créée.");
    }

    public async Task<NoteByIdDto> GetNoteByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync(
            $"api/Note/{id}",
            cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<NoteByIdDto>(
            cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "Impossible de récupérer la note.");
    }

    public async Task<UpdateNoteDto> UpdateNoteAsync(
        Guid id,
        UpdateNoteDto updateNoteDto,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"api/Note/{id}",
            updateNoteDto,
            cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UpdateNoteDto>(
            cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "Impossible de récupérer la note mise à jour.");
    }

    public async Task DeleteNoteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync(
            $"api/Note/{id}",
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
