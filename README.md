# MultiAgentVideoEditor

This is a multi-agent video editor which takes a video and strips down all the fluff so you can just watch the juicy parts.

YouTube has a minimum video length for mid-roll monetization of 8 minutes. A lot of the videos on the platform could convey the same message in 1 minute but they have to overly water down the message so that you can ultimately be fed with more advertisements. To keep the engagement high even while watering down the content, dark patterns, like cliffhangers and generating hype with fluff are used making it difficult to leave the video once started.

How would these videos look like if creators put respect for your time before metrics and money? This multi-agent video editor answers your question.

## Build

```bash
dotnet build
```

## Run

1. Set your OpenRouter API key:
   ```bash
   dotnet user-secrets set "OpenRouterApiKey" "your-key"
   ```
2. Place a video named `video.mp4` in the `Input/` folder.
3. Run:
   ```bash
   dotnet run
   ```

## Output

Edited videos are written to `Output/` (e.g. `video_edited_20260601120000.mp4`).
