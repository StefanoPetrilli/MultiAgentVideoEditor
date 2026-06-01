using AgenticVideoEditor.Components.AudioExtraction.Services;
using AgenticVideoEditor.Components.SpeechToText.Repositories;
using AgenticVideoEditor.Components.SpeechToText.Services;
using AgenticVideoEditor.Components.TopicAnalysis.Repositories;
using AgenticVideoEditor.Components.TopicAnalysis.Services;
using AgenticVideoEditor.Components.VideoEditing.Repositories;
using AgenticVideoEditor.Components.VideoEditing.Services;
using AgenticVideoEditor.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace AgenticVideoEditor.Extensions;

public static class HostBuilderExtensions
{
    public static IHostApplicationBuilder AddAgenticVideoEditorConfiguration(this IHostApplicationBuilder builder)
    {
        builder.Configuration.AddUserSecrets<Program>(optional: true);
        builder.Services.Configure<AgenticVideoEditorSettings>(builder.Configuration.GetSection("AgenticVideoEditor"));

        builder.Services.PostConfigure<AgenticVideoEditorSettings>(options =>
        {
            if (string.IsNullOrEmpty(options.OpenRouterApiKey))
            {
                options.OpenRouterApiKey = builder.Configuration["OpenRouterApiKey"];
            }
        });

        return builder;
    }

    public static IHostApplicationBuilder AddAgenticVideoEditorServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<AgenticVideoEditorSettings>>().Value);
        builder.Services.AddSingleton<IAudioExtractionService, AudioExtractionService>();

        builder.Services.AddSingleton<ITranscriptionRepository>(sp =>
            new TranscriptionRepository(sp.GetRequiredService<AgenticVideoEditorSettings>().OutputFolder));
        builder.Services.AddSingleton<ISpeechToTextService>(sp =>
        {
            var settings = sp.GetRequiredService<AgenticVideoEditorSettings>();
            return new VoskSpeechToTextService(
                settings.Language,
                settings.TempFolder,
                settings.SkipTranscription,
                sp.GetRequiredService<ITranscriptionRepository>());
        });

        builder.Services.AddSingleton<ITopicRepository>(sp =>
            new TopicRepository(sp.GetRequiredService<AgenticVideoEditorSettings>().OutputFolder));
        builder.Services.AddSingleton<ITopicAgentService>(sp =>
        {
            var settings = sp.GetRequiredService<AgenticVideoEditorSettings>();
            return new TopicAgentService(
                settings.OpenRouterApiKey ?? "",
                settings.OpenRouterEndpoint,
                settings.OrchestratorAgentModelName,
                sp.GetRequiredService<ITopicRepository>());
        });

        builder.Services.AddSingleton<IEditorResultRepository, EditorResultRepository>();
        builder.Services.AddSingleton<IEditorAgentService>(sp =>
        {
            var settings = sp.GetRequiredService<AgenticVideoEditorSettings>();
            return new EditorAgentService(settings.OpenRouterApiKey ?? "", settings.OpenRouterEndpoint, settings.EditorAgentModelName, settings.TargetDurationSeconds);
        });
        builder.Services.AddSingleton<IVideoEditingService>(sp =>
            new VideoEditingService(sp.GetRequiredService<AgenticVideoEditorSettings>().OutputFolder));
        builder.Services.AddSingleton<IReviewerAgentService>(sp =>
            new ReviewerAgentService(sp.GetRequiredService<AgenticVideoEditorSettings>().TargetDurationSeconds));
        builder.Services.AddSingleton<IEditorReviewerWorkflowService>(sp =>
        {
            var settings = sp.GetRequiredService<AgenticVideoEditorSettings>();
            return new EditorReviewerWorkflowService(
                sp.GetRequiredService<IEditorAgentService>(),
                sp.GetRequiredService<IReviewerAgentService>(),
                sp.GetRequiredService<IEditorResultRepository>(),
                settings.OpenRouterApiKey ?? "",
                settings.OpenRouterEndpoint,
                settings.EditorAgentModelName,
                settings.ReviewerAgentModelName);
        });

        return builder;
    }
}