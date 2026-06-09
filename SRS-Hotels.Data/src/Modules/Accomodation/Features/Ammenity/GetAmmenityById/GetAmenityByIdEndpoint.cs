using Carter;
using MediatR;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.GetAmmenityById
{
    public record AmenityByIdResponse(
       Guid Id,
       string Name,
       bool IsAvailable
   );
    public class GetAmenityByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/accommodation/amenities/{id:guid}", async (
                Guid id,
                ISender sender) =>
            {
                var query = new GetAmmenityByIdQuery(id);

                var result = await sender.Send(query);

                return Results.Ok(result);
            })
            .RequireAuthorization()
            .WithTags("Amenities")
            .WithName("GetAmenityById");
        }
    }
}
