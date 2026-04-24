using LegalRag.Application.Commands.GenerateReport;
using LegalRag.Application.Commands.IngestDocument;
using LegalRag.Application.Queries.ListMatters;
using LegalRag.Application.Queries.SearchSections;
using Microsoft.Extensions.DependencyInjection;

namespace LegalRag.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IngestDocumentHandler>();
        services.AddScoped<SearchSectionsHandler>();
        services.AddScoped<GenerateReportHandler>();
        services.AddScoped<ListMattersHandler>();
        return services;
    }
}
