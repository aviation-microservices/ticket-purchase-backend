using Flights.Flights;
using System.Linq;
using JasperFx.Core;

namespace Flights.Api.Functions;

public static class QueryFilterFunctions
{
    public static IQueryable<Flight> QueryGetFilter(
        this IQueryable<Flight> query,
        IDictionary<string, object?> filterList
        )
    {
        query = query.Where(s => !string.IsNullOrEmpty(s.DepartureAirport));
        if (filterList.ContainsKey("from") && filterList["from"] != null)
            query = query.Where(x => x.DepartureAirport.Contains((filterList["from"] as string)!));

        if (filterList.ContainsKey("to") && filterList["to"] != null)
            query = query.Where(x => x.ArrivalAirport.Contains((filterList["to"] as string)!));

        if (filterList.ContainsKey("arrivalDate") && filterList["arrivalDate"] != null)
            query = query.Where(x =>
                (DateTime)filterList["arrivalDate"]! <= x.ArrivalDate &&
                x.ArrivalDate <= ((DateTime)filterList["arrivalDate"]!).AddDays(1)
            );

        if (filterList.ContainsKey("departureDate") && filterList["departureDate"] != null)
            query = query.Where(x =>
                (DateTime)filterList["departureDate"]! <= x.DepartureDate &&
                x.DepartureDate <= ((DateTime)filterList["departureDate"]!).AddDays(1)
            );

        return query;
    }
}