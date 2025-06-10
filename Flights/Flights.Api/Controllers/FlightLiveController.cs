using System.Collections.Immutable;
using System.Net.Mime;
using Core.Marten.Commands;
using Marten;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Flights.Api.Requests;
using Flights.Flights;
using Marten.Linq;
using Marten.Pagination;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Annotations;
using Marten.Events;
using System.Threading;
using Flights.Api.Functions;
using Flights.Flights.FlightStatistics;
using Flights.Flights.Subscriptions;
using MassTransit.Initializers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Core.Marten.Rabbit;
using System.Globalization;

namespace Flights.Api.Controllers;

[ApiController]
[Route("api/Flight/streams")]
public class FlightLiveController(
    IQuerySession querySession,
    FlightStatisticsSubscription flightStatisticsSubscription,
    FlightSubscription flightSubscription) : 
    ControllerBase
{
    [SwaggerIgnore]
    [HttpGet("{id:guid}")]
    public async Task GetFlight(Guid id, CancellationToken ct) =>
        await PrepareResponse(flightSubscription, async (_, e) =>
        {
            if (e.StreamId == id)
                await SendResponse(await querySession.LoadAsync<Flight>(id, ct), ct);
        }, ct);

    [SwaggerIgnore]
    [HttpGet("Popularity")]
    public async Task GetPopularity(
        string? from,
        string? to,
        DateTime? departureDate,
        DateTime? arrivalDate,
        CancellationToken ct,
        int pageSize = 10,
        int page = 0
    )
    {
        IEnumerable<Flight> flights;
        if (Request.Cookies.TryGetValue("flights", out var flightsString))
        {
            flights = await querySession.LoadManyAsync<Flight>(
                ct,
                JsonConvert.DeserializeObject<IEnumerable<Guid>>(flightsString) ?? Array.Empty<Guid>()
            );
        }
        else
        {
            flights = (await querySession
                    .Query<Flight>()
                    .QueryGetFilter(new Dictionary<string, object?>
                    {
                        { "from", from },
                        { "to", to },
                        { "departureDate", departureDate },
                        { "arrivalDate", arrivalDate }
                    })
                    .ToPagedListAsync(page == 0 ? 1 : page, pageSize, token: ct))
                .ToImmutableList();
        }

        await PrepareResponse(
            flightStatisticsSubscription,
            async (_, _) => await SendResponse(
                await querySession.LoadManyAsync<FlightStatistics>(ct, flights.Select(s => s.Id)),
                ct
            ),
            ct
        );

    }

    [SwaggerIgnore]
    [HttpGet("TopPopularity")]
    public async Task GetTopPopularity(CancellationToken ct, int range = 5)
    {
        await PrepareResponse(flightStatisticsSubscription,
            async (_, _) =>
            {
                var query = querySession
                    .Query<FlightStatistics>()
                    .ToList()
                    .Join(
                        querySession.Query<Flight>(),
                        s => s.Id,
                        f => f.Id,
                        (statistic, flight) => new
                        {
                            statistic.Popularity,
                            flight.ArrivalAirport,
                            flight.DepartureAirport,
                            Week = ISOWeek.GetWeekOfYear(flight.DepartureDate)
                        }
                    );
                await SendResponse(
                    new
                    {
                        TopArrivalAirport = query
                            .GroupBy(q => q.ArrivalAirport)
                            .OrderBy(group => group.Average(e => e.Popularity))
                            .Take(range),
                        TopDepartureAirport = query
                            .GroupBy(q => q.DepartureAirport)
                            .OrderBy(group => group.Average(e => e.Popularity))
                            .Take(range),
                        Week = query
                            .GroupBy(q => q.Week)
                            .OrderBy(group => group.Average(e => e.Popularity))
                            .Take(range)
                            .Select(e => new
                            {
                                from = ISOWeek.ToDateTime(DateTime.Now.Year, e.Key, DayOfWeek.Monday),
                                to = ISOWeek.ToDateTime(DateTime.Now.Year, e.Key + 1, DayOfWeek.Monday)
                            }),
                    },
                    ct);
            },
            ct
        );
    }

    [SwaggerIgnore]
    [HttpGet("LastChange")]
    public async Task GetLastChange(CancellationToken ct) =>
        await PrepareResponse(flightSubscription,
            async (_, e) => await SendResponse(
                new { e.StreamId, Type = e.Data.GetType().Name },
                ct
            ),
            ct
        );

    private async Task SendResponse(object? data, CancellationToken ct)
    {
        await Response.WriteAsync(
            "data: " + JsonConvert.SerializeObject(data) + "\n\n",
            cancellationToken: ct
        );
        await Response.Body.FlushAsync(ct);
    }

    private async Task PrepareResponse<TEvent>(
        IEventHandlerSubscription<TEvent> subscription,
        EventHandler<TEvent> eventHandler,
        CancellationToken ct
    )
    {
        Response.Headers.Add("Content-Type", MediaTypeNames.Text.EventStream);
        subscription.EventIncoming += eventHandler;
        ct.Register(() => subscription.EventIncoming -= eventHandler);
        await Task.Run(ct.WaitHandle.WaitOne, ct);

    }
}