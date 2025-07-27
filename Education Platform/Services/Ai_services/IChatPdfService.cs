// In Services/IChatPdfService.cs

using Education_Platform.AI_Models;

namespace Education_Platform.Services.Ai_services;
public interface IChatPdfService
{
    Task<ChatMessage> SendMessageAsync(string sourceId, List<ChatMessage> history);
    Task<string> UploadPdfAndGetSourceIdAsync(string filePath);

    // --- ADD THIS NEW METHOD ---
    Task<string> SummarizePdfAsync(string sourceId, int wordCount);
    Task<string> GenerateQuizJsonAsync(string sourceId);
}