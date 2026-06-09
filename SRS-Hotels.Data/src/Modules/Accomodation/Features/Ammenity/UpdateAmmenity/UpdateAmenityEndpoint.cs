using Carter;
using Mapster;
using MediatR;
using SRS_Hotels.Data.src.BuildingBlocks.Abstractions;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.UpdateAmmenity
{

    public record UpdateAmmenityRequest(

 string Name,
 bool IsAvailable
);

    public record UpdateAmmenityResponse(
       Guid Id,
       string Name,
       bool IsAvailable
   );

    public class UpdateAmenityEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/accommodation/amenities", async (
                UpdateAmmenityRequest request,
                ISender sender) =>
            {
                var command = request.Adapt<UpdateAmmenityCommand>();

                var result = await sender.Send(command);

                var response = result.Adapt<UpdateAmmenityResponse>();

                return Results.Ok(response);
            })
            .RequireAuthorization(policy => policy.RequireRole("Administrator"))
            .WithTags("Amenities")
            .WithName("UpdateAmmenity");
        }
    }
}
