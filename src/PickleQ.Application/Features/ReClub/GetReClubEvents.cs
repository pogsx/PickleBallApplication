using MediatR;
using PickleQ.Application.Common.Models;
using PickleQ.Application.ReClub;

namespace PickleQ.Application.Features.ReClub;

public record GetReClubEventsQuery : IRequest<Result<List<ReClubEvent>>>;

public class GetReClubEventsHandler(IReClubGateway gateway) : IRequestHandler<GetReClubEventsQuery, Result<List<ReClubEvent>>>
{
    public async Task<Result<List<ReClubEvent>>> Handle(GetReClubEventsQuery r, CancellationToken ct)
    {
        try
        {
            var events = await gateway.GetUpcomingEventsAsync(ct);
            return Result<List<ReClubEvent>>.Success(events.ToList());
        }
        catch (Exception ex)
        {
            return Result<List<ReClubEvent>>.Failure($"Couldn't reach ReClub: {ex.Message}");
        }
    }
}
