namespace MultiAgentVideoEditor.Models;

public class MultiAgentVideoEditorSettings
{
    public string? OpenRouterApiKey { get; set; }
    public string OpenRouterEndpoint { get; set; } = "https://openrouter.ai/api/v1";
    public string EditorAgentModelName { get; set; } = "";
    public string ReviewerAgentModelName { get; set; } = "";
    public string OrchestratorAgentModelName { get; set; } = "";
    public string InputFolder { get; set; } = "Input";
    public string OutputFolder { get; set; } = "Output";
    public string TempFolder => Path.Combine(Path.GetTempPath(), "MultiAgentVideoEditor", "Temp");
    public int TargetDurationSeconds { get; set; } = 200;
    public bool SkipTranscription { get; set; } = false;
    public string Language { get; set; } = "en";
}
