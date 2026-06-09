using Carter;
using MediatR;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.GetAmmenities
{
    public record AmenityResponse(
    Guid Id,
    string Name,
    bool IsAvailable
);
    public record AmenityRequest(
);
    public class GetAmenitiesEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/acommodation/amenities", async (ISender sender) =>
            {
                var result = await sender.Send(new GetAmmenitiesQuery());

                return Results.Ok(result);
            })
             .RequireAuthorization()
            .WithTags("Amenities")
            .WithName("GetAmmenities");
        }
    }
}
