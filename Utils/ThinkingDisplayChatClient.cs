using MEAI = Microsoft.Extensions.AI;
using OpenAI.Chat;
using System.ClientModel.Primitives;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace MultiAgentVideoEditor.Utils;

public class ThinkingDisplayChatClient(MEAI.IChatClient innerClient) : MEAI.DelegatingChatClient(innerClient)
{
    public override async Task<MEAI.ChatResponse> GetResponseAsync(
        IEnumerable<MEAI.ChatMessage> chatMessages,
        MEAI.ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        MEAI.ChatResponse response = await base.GetResponseAsync(chatMessages, options, cancellationToken);

        if (response.RawRepresentation is ChatCompletion rawCompletion)
        {
            string? reasoning = ExtractReasoningFromCompletion(rawCompletion);
            if (!string.IsNullOrEmpty(reasoning))
            {
                Console.Write($"\n<think>\n{reasoning}\n</think>\n");
            }
        }

        return response;
    }

    public override async IAsyncEnumerable<MEAI.ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<MEAI.ChatMessage> chatMessages,
        MEAI.ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        bool inThinkingBlock = false;
        await foreach (MEAI.ChatResponseUpdate update in base.GetStreamingResponseAsync(chatMessages, options, cancellationToken))
        {
            if (update.RawRepresentation is StreamingChatCompletionUpdate rawUpdate)
            {
                string? reasoningChunk = ExtractReasoningContent(rawUpdate);
                if (!string.IsNullOrEmpty(reasoningChunk))
                {
                    if (!inThinkingBlock)
                    {
                        Console.Write("\n<think>\n");
                        inThinkingBlock = true;
                    }
                    Console.Write(reasoningChunk);
                }
            }

            yield return update;
        }

        if (inThinkingBlock)
        {
            Console.Write("\n</think>\n");
        }
    }

    private static string? ExtractReasoningContent(StreamingChatCompletionUpdate update)
    {
        try
        {
            BinaryData json = ModelReaderWriter.Write(update);
            using JsonDocument doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("choices", out JsonElement choices) &&
                choices.GetArrayLength() > 0 &&
                choices[0].TryGetProperty("delta", out JsonElement delta))
            {
                foreach (string key in new[] { "reasoning_content", "reasoning" })
                {
                    if (delta.TryGetProperty(key, out JsonElement rc) &&
                        rc.ValueKind == JsonValueKind.String)
                    {
                        return rc.GetString();
                    }
                }
            }
        }
        catch { }

        return null;
    }

    private static string? ExtractReasoningFromCompletion(ChatCompletion completion)
    {
        try
        {
            BinaryData json = ModelReaderWriter.Write(completion);
            using JsonDocument doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("choices", out JsonElement choices) &&
                choices.GetArrayLength() > 0 &&
                choices[0].TryGetProperty("message", out JsonElement message))
            {
                foreach (string key in new[] { "reasoning_content", "reasoning" })
                {
                    if (message.TryGetProperty(key, out JsonElement rc) &&
                        rc.ValueKind == JsonValueKind.String)
                    {
                        return rc.GetString();
                    }
                }
            }
        }
        catch { }

        return null;
    }
}