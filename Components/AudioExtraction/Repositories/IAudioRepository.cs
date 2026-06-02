namespace MultiAgentVideoEditor.Components.AudioExtraction.Repositories;

public interface IAudioRepository
{
    byte[]? AudioData { get; set; }
}

public class AudioRepository : IAudioRepository
{
    public byte[]? AudioData { get; set; }
}