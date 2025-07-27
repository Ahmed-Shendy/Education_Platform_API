// In Services/ITranslationService.cs
using Education_Platform.AI_Models;
using System.Threading.Tasks;
namespace Education_Platform.AI_Models
{
    public interface ITranslationService
    {
        Task<TranslationResponse> TranslatePdfAsync(string filePath, string languageCode);
    }
}