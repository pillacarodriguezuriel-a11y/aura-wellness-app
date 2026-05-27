using System.Threading.Tasks;
using AuraWellness.Models;

namespace AuraWellness.Services
{
    public interface IGeminiService
    {
        // Procesa el texto en lenguaje natural del usuario y devuelve un DailyLog estructurado
        Task<DailyLog?> ProcessDailyLogAsync(string userInput, string? previousLogsContext = null);

        // Genera un consejo de bienestar personalizado basándose en el historial
        Task<string?> GeneratePersonalizedTipAsync(string historySummary);
    }
}
