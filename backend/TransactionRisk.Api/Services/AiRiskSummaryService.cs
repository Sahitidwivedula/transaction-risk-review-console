using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TransactionRisk.Api.Configuration;
using TransactionRisk.Api.Dtos;

namespace TransactionRisk.Api.Services;

public class AiRiskSummaryService : IAiRiskSummaryService
{
    private readonly ITransactionService _transactionService;
    private readonly OpenAiOptions _options;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AiRiskSummaryService> _logger;

    public AiRiskSummaryService(
        ITransactionService transactionService,
        IOptions<OpenAiOptions> options,
        IHttpClientFactory httpClientFactory,
        ILogger<AiRiskSummaryService> logger)
    {
        _transactionService = transactionService;
        _options = options.Value;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<AiRiskSummaryResponseDto?> GenerateSummaryAsync(int transactionId)
    {
        _logger.LogInformation("Generating AI risk summary for TransactionId={TransactionId}", transactionId);

        var tx = await _transactionService.GetTransactionByIdAsync(transactionId);
        if (tx is null)
        {
            _logger.LogWarning("AI summary requested for missing TransactionId={TransactionId}", transactionId);
            return null;
        }

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _logger.LogInformation("No OpenAI API key configured. Returning deterministic demo summary for TransactionId={TransactionId}", transactionId);
            return BuildFallbackSummary(transactionId, tx);
        }

        var prompt = $"""
        You are assisting a bank risk analyst. Write a concise 3-4 sentence risk explanation.
        Do not approve or reject the transaction. Explain risk factors and what an analyst should verify.

        Transaction: {tx.TransactionReference}
        Customer: {tx.CustomerName}
        Amount: {tx.Amount}
        Merchant: {tx.Merchant}
        Country: {tx.Country}
        Risk Score: {tx.RiskScore}
        Risk Level: {tx.RiskLevel}
        Risk Flags: {string.Join(" | ", tx.RiskFlags.Select(f => f.FlagType + ": " + f.Description))}
        """;

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

        var payload = new
        {
            model = _options.Model,
            messages = new[]
            {
                new { role = "system", content = "You generate concise, practical risk review summaries for bank analysts." },
                new { role = "user", content = prompt }
            },
            temperature = 0.2
        };

        try
        {
            var response = await client.PostAsync(_options.Endpoint,
                new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = response.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => "AI service authentication failed. Please verify the configured API key.",
                    HttpStatusCode.TooManyRequests => "AI service rate limit was reached. Please try again later.",
                    HttpStatusCode.InternalServerError => "AI service returned a server error. Please use the risk flags and customer history for manual review.",
                    _ => $"AI service returned {(int)response.StatusCode} {response.StatusCode}. Please use the risk flags and customer history for manual review."
                };

                _logger.LogWarning("AI service failed for TransactionId={TransactionId}. StatusCode={StatusCode}",
                    transactionId,
                    response.StatusCode);

                return new AiRiskSummaryResponseDto(transactionId, errorMessage);
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);
            var content = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()
                          ?? "No AI summary was generated.";

            _logger.LogInformation("AI risk summary generated successfully for TransactionId={TransactionId}", transactionId);
            return new AiRiskSummaryResponseDto(transactionId, content);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "AI service HTTP failure for TransactionId={TransactionId}", transactionId);
            return new AiRiskSummaryResponseDto(transactionId,
                "AI service could not be reached. Please review the risk flags and customer history manually.");
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "AI service returned an unexpected response for TransactionId={TransactionId}", transactionId);
            return new AiRiskSummaryResponseDto(transactionId,
                "AI service returned an unexpected response. Please review the risk flags and customer history manually.");
        }
    }

    private static AiRiskSummaryResponseDto BuildFallbackSummary(int transactionId, TransactionDto tx)
    {
        var flags = tx.RiskFlags.Any()
            ? string.Join("; ", tx.RiskFlags.Select(f => $"{f.FlagType}: {f.Description}"))
            : "No explicit risk flags were captured.";

        var summary = $"AI demo summary: Transaction {tx.TransactionReference} is rated {tx.RiskLevel} with a score of {tx.RiskScore}. " +
                      $"The key reasons are: {flags}. Recommended action: review customer history, validate location/device context, and document approval or escalation notes.";

        return new AiRiskSummaryResponseDto(transactionId, summary);
    }
}
