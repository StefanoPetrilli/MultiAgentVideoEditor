using MultiAgentVideoEditor.Components.AudioExtraction.Services;
using MultiAgentVideoEditor.Components.SpeechToText.Services;
using MultiAgentVideoEditor.Components.TopicAnalysis.Services;
using MultiAgentVideoEditor.Components.VideoEditing.Services;
using MultiAgentVideoEditor.Extensions;
using MultiAgentVideoEditor.Models;
using MultiAgentVideoEditor.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder
    .AddMultiAgentVideoEditorConfiguration()
    .AddMultiAgentVideoEditorServices();

using IHost host = builder.Build();

var settings = host.Services.GetRequiredService<MultiAgentVideoEditorSettings>();

if (string.IsNullOrEmpty(settings.OpenRouterApiKey))
{
    Console.WriteLine("Error: OpenRouterApiKey not found in configuration or User Secrets.");
    return;
}

var audioService = host.Services.GetRequiredService<IAudioExtractionService>();
var sttService = host.Services.GetRequiredService<ISpeechToTextService>();
var topicService = host.Services.GetRequiredService<ITopicAgentService>();
var videoEditingService = host.Services.GetRequiredService<IVideoEditingService>();
var editorReviewerWorkflowService = host.Services.GetRequiredService<IEditorReviewerWorkflowService>();

string videoPath = JsonUtils.EnsureVideoExists(settings.InputFolder);
Console.WriteLine($"Video found: {Path.GetFileName(videoPath)}");

using var audioStream = await audioService.ExtractAudioAsync(videoPath);

var transcription = await sttService.TranscribeAsync(audioStream);

var topicAnalysis = await topicService.AnalyzeTopicAsync(transcription);

Console.WriteLine($"Topic: {topicAnalysis.VideoTopic}");

Console.WriteLine("Starting Editor-Reviewer Loop...");
var finalEditorResult = await editorReviewerWorkflowService.RunEditorReviewerLoopAsync(transcription, topicAnalysis);

Console.WriteLine("Starting Video Editing...");
string editingResult = await videoEditingService.CreateVideoAsync(videoPath, finalEditorResult);
Console.WriteLine($"Video Editing Result: {editingResult}");

Console.WriteLine("Pipeline complete.");
