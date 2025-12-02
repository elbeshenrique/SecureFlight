using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using SecureFlight.Api.Utils;
using SecureFlight.Core;
using SecureFlight.Core.DataTransferObjects;
using SecureFlight.Core.Entities;
using SecureFlight.Core.Interfaces;
using SecureFlight.Core.Mapping;

namespace SecureFlight.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class FlightsController(IService<Flight> flightService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FlightDataTransferObject>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get()
    {
        OperationResult<IReadOnlyList<Flight>>? flights = await flightService.GetAllAsync();
        return flights.Succeeded
            ? Ok(flights.Result.Select(x => x.ToFlightDto()))
            : Problem(flights.ErrorResult.Message, statusCode: flights.ErrorResult.Code.ToHttpStatusCode(), title: "Error Retrieving Flights");
    }

    [HttpPost("/search")]
    [ProducesResponseType(typeof(IEnumerable<FlightDataTransferObject>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByOrigin([FromBody] FlightSearchDataTransferObject flightDto)
    {
        Expression<Func<Flight, bool>> predicate = (flightDto.OriginAirport, flightDto.DestinationAirport) switch
        {
            var (origin, destination) when !string.IsNullOrWhiteSpace(origin) && !string.IsNullOrWhiteSpace(destination) =>
                f => f.OriginAirport == origin && f.DestinationAirport == destination,
            var (origin, destination) when string.IsNullOrWhiteSpace(origin) && !string.IsNullOrWhiteSpace(destination) =>
                f => f.DestinationAirport == destination,
            var (origin, destination) when !string.IsNullOrWhiteSpace(origin) && string.IsNullOrWhiteSpace(destination) =>
                f => f.DestinationAirport == destination,
            _ => f => false
        };
        
        OperationResult<IReadOnlyList<Flight>>? flights = await flightService
            .FilterAsync(predicate);

        return flights.Succeeded
            ? Ok(flights.Result.Select(x => x.ToFlightDto()))
            : Problem(flights.ErrorResult.Message, statusCode: flights.ErrorResult.Code.ToHttpStatusCode(), title: "Error Retrieving Flights");
    }
}