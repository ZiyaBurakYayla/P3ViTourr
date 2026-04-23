using System.Threading.Tasks;

namespace P3ViTourr.Services.OpenAIServices
{
    public interface IOpenAIToxicityService
    {
        Task<bool> IsTextToxicAsync(string text);
    }
}