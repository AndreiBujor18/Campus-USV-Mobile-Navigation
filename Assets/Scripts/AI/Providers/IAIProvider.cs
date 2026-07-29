using System.Threading.Tasks;

public interface IAIProvider
{
    Task<CampusAIProviderResult> ResolveAsync(
        string userMessage,
        CampusAIProviderContext context);
}