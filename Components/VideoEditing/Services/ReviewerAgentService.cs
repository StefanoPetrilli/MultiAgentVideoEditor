using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MultiAgentVideoEditor.Components.VideoEditing.Services;

public class ReviewerAgentService(int targetDurationSeconds) : IReviewerAgentService
{
    public ChatClientAgent CreateAgent(IChatClient baseClient)
    {
        return new ChatClientAgent(
            baseClient,
            instructions: $"""
                You are a video review agent. Your task is to evaluate the segments selected by the Editor Agent using a strict rubric.
                The Editor Agent will provide segments with timestamps and the corresponding text.
                The total combined duration of selected segments MUST NOT exceed {targetDurationSeconds} seconds.

                ### EVALUATION RUBRIC:
                1. DURATION: Sum of all segments must be <= {targetDurationSeconds}s. The sum of the segments durations should be close to the requested duration.
                2. SEGMENT INTEGRITY: Verify that the Editor has used the segments EXACTLY as provided in the original transcription. If any segment has been trimmed, split, or has modified timestamps, REJECT the selection.
                3. NARRATIVE FLOW: Does the selection have a clear beginning, middle, and end? Use the segment text to evaluate the flow of the story.
                4. VALUE DENSITY: Are these the most important parts, or is there "filler" included?
                5. COHESION: If you only watch these parts (reading the provided text), does the core message still make sense?

                ### DECISION CRITERIA:
                - If the selection passes ALL criteria with high quality, reply ONLY with the word 'APPROVED'.
                - If the selection is generic, incoherent, exceeds duration, or violates SEGMENT INTEGRITY, provide specific, "critique-style" feedback.
                  Tell the Editor Agent exactly which segments to remove or which narrative themes are missing.

                Be strict. Do not approve mediocre selections.
                """,
            name: "Reviewer",
            description: "Evaluates the narrative segments selected by the Editor.");
    }
}