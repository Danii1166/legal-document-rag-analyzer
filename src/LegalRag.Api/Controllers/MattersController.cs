using Asp.Versioning;
using LegalRag.Application.Commands.GenerateReport;
using LegalRag.Application.Commands.IngestDocument;
using LegalRag.Application.Queries.ListMatters;
using LegalRag.Application.Queries.SearchSections;
using Microsoft.AspNetCore.Mvc;

namespace LegalRag.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/matters")]
[Produces("application/json")]
public sealed class MattersController : ControllerBase
{
    private readonly ListMattersHandler _listMatters;
    private readonly SearchSectionsHandler _searchSections;
    private readonly GenerateReportHandler _generateReport;
    private readonly IngestDocumentHandler _ingestDocument;

    public MattersController(
        ListMattersHandler listMatters,
        SearchSectionsHandler searchSections,
        GenerateReportHandler generateReport,
        IngestDocumentHandler ingestDocument)
    {
        _listMatters = listMatters;
        _searchSections = searchSections;
        _generateReport = generateReport;
        _ingestDocument = ingestDocument;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        var result = await _listMatters.HandleAsync(cancellationToken);
        return Ok(result.Value!.Select(m => new
        {
            matterId = m.MatterId.ToString(),
            sectionCount = m.SectionCount,
            displayName = m.DisplayName
        }));
    }

    [HttpPost("{matterId}/documents")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> IngestAsync(
        string matterId,
        [FromBody] IngestDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new IngestDocumentCommand(
            matterId,
            request.SourceDocument,
            request.Sections.Select(s => new IngestSectionInput(s.Title, s.Content, s.Ordinal)).ToList());

        var result = await _ingestDocument.HandleAsync(command, cancellationToken);
        if (result.IsFailure)
        {
            return Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest);
        }

        return Created($"/api/v1/matters/{matterId}", result.Value);
    }

    [HttpPost("{matterId}/search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchAsync(
        string matterId,
        [FromBody] SearchRequest request,
        CancellationToken cancellationToken)
    {
        var query = new SearchSectionsQuery(matterId, request.Query, request.TopK ?? 5);
        var result = await _searchSections.HandleAsync(query, cancellationToken);
        if (result.IsFailure)
        {
            return Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest);
        }

        return Ok(new
        {
            matterId,
            query = request.Query,
            hits = result.Value
        });
    }

    [HttpPost("{matterId}/reports")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateReportAsync(
        string matterId,
        [FromBody] GenerateReportRequest request,
        CancellationToken cancellationToken)
    {
        var command = new GenerateReportCommand(matterId, request.ClaimSummary, request.TopK ?? 4);
        var result = await _generateReport.HandleAsync(command, cancellationToken);
        if (result.IsFailure)
        {
            return Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest);
        }

        var report = result.Value!;
        return Ok(new
        {
            reportId = report.ReportId,
            matterId = report.MatterId.ToString(),
            title = report.Title,
            body = report.Body,
            citations = report.Citations,
            generatedAtUtc = report.GeneratedAtUtc
        });
    }
}

public sealed record IngestDocumentRequest(
    string SourceDocument,
    IReadOnlyList<IngestSectionRequest> Sections);

public sealed record IngestSectionRequest(string Title, string Content, int Ordinal);

public sealed record SearchRequest(string Query, int? TopK = 5);

public sealed record GenerateReportRequest(string ClaimSummary, int? TopK = 4);
