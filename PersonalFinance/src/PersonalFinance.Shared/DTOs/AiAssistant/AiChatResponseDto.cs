using PersonalFinance.Shared.Contracts;

namespace PersonalFinance.Shared.DTOs.AiAssistant;

/// <summary>
/// Response DTO for the AI assistant's reply.
/// </summary>
public class AiChatResponseDto
{
    public string? BudgetWarning { get; set; }

    /// <summary>
    /// The AI assistant's response message.
    /// </summary>
    public string Response { get; set; } = string.Empty;

    /// <summary>
    /// The keyed entry of <see cref="Response"/> when it is a fixed server reply rather than model-written text, so the
    /// Web app can show it in the reader's language (#381); null for a model reply.
    /// </summary>
    public ApiErrorEntryDto? FixedText { get; set; }

    /// <summary>
    /// The model used for the response (e.g., "gpt-4o-mini").
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// True when the response is a canned refusal or acknowledgement and did not call the LLM.
    /// </summary>
    public bool IsRefusal { get; set; }

    /// <summary>
    /// Non-fiduciary disclaimer shown with AI-generated financial guidance, or null for canned responses.
    /// </summary>
    public string? Disclaimer { get; set; }

    /// <summary>
    /// The Term the reply is about when the request named a Published Term Entry, so the Web app labels it "AI answer,
    /// not reviewed"; null otherwise, including for an unknown slug.
    /// </summary>
    public string? AboutTerm { get; set; }

    /// <summary>
    /// Timestamp of the response in UTC.
    /// </summary>
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
