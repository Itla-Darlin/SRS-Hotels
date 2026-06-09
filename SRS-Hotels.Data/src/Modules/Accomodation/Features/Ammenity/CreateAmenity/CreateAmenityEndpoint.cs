using Carter;
using Mapster;
using MediatR;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.CreateAmmenity
{
    public record CreateAmenityResponse(
        Guid Id,
        string Name,
        bool IsAvailable
    );

    public record CreateAmenityRequest(string Name);
    public class CreateAmenityEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/acommodation/amenities", async (
                CreateAmenityRequest request,
                ISender sender) =>
            {
                var command = request.Adapt<CreateAmenityCommand>();

                var result = await sender.Send(command);

                var response = result.Adapt<CreateAmenityResponse>();

                return Results.Ok(response);
            })
            .RequireAuthorization(policy => policy.RequireRole("Administrator"))
            .WithTags("Amenities")
            .WithName("CreateAmenity");
        }
    }
}

