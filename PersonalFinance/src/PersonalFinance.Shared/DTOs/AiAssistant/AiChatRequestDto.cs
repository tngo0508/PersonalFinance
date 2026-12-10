namespace PersonalFinance.Shared.DTOs.AiAssistant;

/// <summary>
/// Request DTO for sending a chat message to the AI assistant.
/// </summary>
public class AiChatRequestDto
{
    /// <summary>
    /// The user's message to send to the AI assistant.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Optional conversation history for context (previous messages).
    /// </summary>
    public List<ChatMessageDto>? ConversationHistory { get; set; }

    /// <summary>
    /// The slug of the Term Entry the reader is asking about (Ask the AI, #521), or null. Only the slug is sent:
    /// ApiService loads the entry's Published text itself.
    /// </summary>
    public string? TermSlug { get; set; }
}
