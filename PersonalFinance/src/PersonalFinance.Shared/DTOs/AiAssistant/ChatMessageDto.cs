namespace PersonalFinance.Shared.DTOs.AiAssistant;

/// <summary>
/// Represents a single chat message in the conversation history.
/// </summary>
public class ChatMessageDto
{
    /// <summary>
    /// The role of the message sender ("user" or "assistant").
    /// </summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// The content of the message.
    /// </summary>
    public string Content { get; set; } = string.Empty;
}
