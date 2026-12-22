using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;
namespace packrat.Models;

public partial class HistoryItem : ObservableObject
{
    [JsonPropertyName("name")]   public string ZipName { get; set; } = "";
    [JsonPropertyName("source")] public string SourceName { get; set; } = "";
    [JsonPropertyName("finalname")] public string Finalname { get; set; } = "";
    [JsonPropertyName("size")]   public double Size { get; set; }
    private bool _uploaded;

    [JsonPropertyName("status")]
    public bool Uploaded
    {
        get => _uploaded;
        set => SetProperty(ref _uploaded, value);
    }
    [JsonPropertyName("algo")]   public string? Algorithm { get; set; }
}