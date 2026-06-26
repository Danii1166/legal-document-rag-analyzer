using LegalRag.Application.Abstractions;
using LegalRag.Infrastructure.Embeddings;
using LegalRag.Infrastructure.Options;
using LegalRag.Infrastructure.Persistence;
using LegalRag.Infrastructure.Reports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LegalRag.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AiOptions>(configuration.GetSection(AiOptions.SectionName));

        services.AddSingleton<DeterministicEmbeddingService>();
        services.AddSingleton<IEmbeddingService>(sp => sp.GetRequiredService<DeterministicEmbeddingService>());
        services.AddSingleton<IDocumentStore, InMemoryDocumentStore>();
        services.AddSingleton<IReportGenerator, TemplateReportGenerator>();

        return services;
    }
}
