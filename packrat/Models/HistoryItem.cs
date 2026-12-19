using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;
namespace packrat.Models;

public partial class HistoryItem : ObservableObject
{
    [JsonPropertyName("name")]   public string ZipName { get; set; } = "";
    [JsonPropertyName("source")] public string SourceName { get; set; } = "";
    [JsonPropertyName("size")]   public double Size { get; set; }
    [JsonPropertyName("status")] public bool Uploaded { get; set; }
    [JsonPropertyName("algo")]   public string? Algorithm { get; set; }
}