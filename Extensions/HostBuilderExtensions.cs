using MultiAgentVideoEditor.Components.AudioExtraction.Services;
using MultiAgentVideoEditor.Components.SpeechToText.Repositories;
using MultiAgentVideoEditor.Components.SpeechToText.Services;
using MultiAgentVideoEditor.Components.TopicAnalysis.Repositories;
using MultiAgentVideoEditor.Components.TopicAnalysis.Services;
using MultiAgentVideoEditor.Components.VideoEditing.Repositories;
using MultiAgentVideoEditor.Components.VideoEditing.Services;
using MultiAgentVideoEditor.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace MultiAgentVideoEditor.Extensions;

public static class HostBuilderExtensions
{
    public static IHostApplicationBuilder AddMultiAgentVideoEditorConfiguration(this IHostApplicationBuilder builder)
    {
        builder.Configuration.AddUserSecrets<Program>(optional: true);
        builder.Services.Configure<MultiAgentVideoEditorSettings>(builder.Configuration.GetSection("MultiAgentVideoEditor"));

        builder.Services.PostConfigure<MultiAgentVideoEditorSettings>(options =>
        {
            if (string.IsNullOrEmpty(options.OpenRouterApiKey))
            {
                options.OpenRouterApiKey = builder.Configuration["OpenRouterApiKey"];
            }
        });

        return builder;
    }

    public static IHostApplicationBuilder AddMultiAgentVideoEditorServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<MultiAgentVideoEditorSettings>>().Value);
        builder.Services.AddSingleton<IAudioExtractionService, AudioExtractionService>();

        builder.Services.AddSingleton<ITranscriptionRepository>(sp =>
            new TranscriptionRepository(sp.GetRequiredService<MultiAgentVideoEditorSettings>().OutputFolder));
        builder.Services.AddSingleton<ISpeechToTextService>(sp =>
        {
            var settings = sp.GetRequiredService<MultiAgentVideoEditorSettings>();
            return new VoskSpeechToTextService(
                settings.Language,
                settings.TempFolder,
                settings.SkipTranscription,
                sp.GetRequiredService<ITranscriptionRepository>());
        });

        builder.Services.AddSingleton<ITopicRepository>(sp =>
            new TopicRepository(sp.GetRequiredService<MultiAgentVideoEditorSettings>().OutputFolder));
        builder.Services.AddSingleton<ITopicAgentService>(sp =>
        {
            var settings = sp.GetRequiredService<MultiAgentVideoEditorSettings>();
            return new TopicAgentService(
                settings.OpenRouterApiKey ?? "",
                settings.OpenRouterEndpoint,
                settings.OrchestratorAgentModelName,
                sp.GetRequiredService<ITopicRepository>());
        });

        builder.Services.AddSingleton<IEditorResultRepository, EditorResultRepository>();
        builder.Services.AddSingleton<IEditorAgentService>(sp =>
        {
            var settings = sp.GetRequiredService<MultiAgentVideoEditorSettings>();
            return new EditorAgentService(settings.OpenRouterApiKey ?? "", settings.OpenRouterEndpoint, settings.EditorAgentModelName, settings.TargetDurationSeconds);
        });
        builder.Services.AddSingleton<IVideoEditingService>(sp =>
            new VideoEditingService(sp.GetRequiredService<MultiAgentVideoEditorSettings>().OutputFolder));
        builder.Services.AddSingleton<IReviewerAgentService>(sp =>
            new ReviewerAgentService(sp.GetRequiredService<MultiAgentVideoEditorSettings>().TargetDurationSeconds));
        builder.Services.AddSingleton<IEditorReviewerWorkflowService>(sp =>
        {
            var settings = sp.GetRequiredService<MultiAgentVideoEditorSettings>();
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