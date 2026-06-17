using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using PickleQ.Application.ReClub;
using PickleQ.Domain.Enums;

namespace PickleQ.Infrastructure.ReClub;

// Skeleton HTTP adapter for the real ReClub API.
//
// ReClub does not publish a public developer API, so the exact base URL, auth
// scheme, endpoints and JSON shapes below are PLACEHOLDERS. Once you obtain API
// access from ReClub (support@reclub.co), fill in:
//   1. appsettings: "ReClub": { "Mode": "Http", "BaseUrl": "...", "ApiKey": "..." }
//   2. the endpoint paths and the JSON->DTO mapping (the two private records).
public class HttpReClubGateway : IReClubGateway
{
    private readonly HttpClient _http;

    public HttpReClubGateway(HttpClient http, IConfiguration config)
    {
        _http = http;
        var baseUrl = config["ReClub:BaseUrl"];
        if (!string.IsNullOrWhiteSpace(baseUrl)) _http.BaseAddress = new Uri(baseUrl);
        var apiKey = config["ReClub:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
    }

    public async Task<IReadOnlyList<ReClubEvent>> GetUpcomingEventsAsync(CancellationToken ct = default)
    {
        // TODO: replace "events/upcoming" with the real ReClub endpoint.
        var dtos = await _http.GetFromJsonAsync<List<ReClubEventResponse>>("events/upcoming", ct)
                   ?? new List<ReClubEventResponse>();
        return dtos.Select(Map).ToList();
    }

    public async Task<ReClubEvent?> GetEventAsync(string externalId, CancellationToken ct = default)
    {
        // TODO: replace "events/{id}" with the real ReClub endpoint.
        var dto = await _http.GetFromJsonAsync<ReClubEventResponse>($"events/{externalId}", ct);
        return dto is null ? null : Map(dto);
    }

    private static ReClubEvent Map(ReClubEventResponse e) => new(
        e.Id, e.Name, e.StartsAt, e.Venue ?? "", e.CourtCount,
        (e.Players ?? new()).Select(p => new ReClubMember(
            p.Id, p.Name, ParseSkill(p.SkillLevel), p.PhotoUrl, p.Phone)).ToList());

    private static SkillLevel ParseSkill(string? s) => s?.ToLowerInvariant() switch
    {
        "beginner" => SkillLevel.Beginner,
        "lower" or "lowerintermediate" => SkillLevel.LowerIntermediate,
        "advanced" => SkillLevel.Advanced,
        "pro" => SkillLevel.Pro,
        _ => SkillLevel.Intermediate
    };

    // Shapes ReClub would return — adjust property names to match the real payload.
    private record ReClubEventResponse(string Id, string Name, DateTimeOffset StartsAt, string? Venue, int CourtCount, List<ReClubPlayerResponse>? Players);
    private record ReClubPlayerResponse(string Id, string Name, string? SkillLevel, string? PhotoUrl, string? Phone);
}
