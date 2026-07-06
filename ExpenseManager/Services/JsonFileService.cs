using System.Text;
using CommunityToolkit.Maui.Storage;

namespace ExpenseManager.Services;

public sealed class JsonFileService : IJsonFileService
{
    public async Task<string?> PickJsonAsync()
    {
        var options = new PickOptions
        {
            PickerTitle = "Select JSON file",
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, [".json"] }
            })
        };

        var file = await FilePicker.Default.PickAsync(options);
        if (file is null)
        {
            return null;
        }

        await using var stream = await file.OpenReadAsync();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }

    public async Task<bool> SaveJsonAsync(string fileName, string json, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var result = await FileSaver.Default.SaveAsync(fileName, stream, cancellationToken);
        return result.IsSuccessful;
    }
}
