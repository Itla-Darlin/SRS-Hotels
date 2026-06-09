using Mapster;
using Microsoft.EntityFrameworkCore;
using SRS_Hotels.Data.src.BuildingBlocks.Abstractions;
using SRS_Hotels.Data.src.Modules.Accomodation.Domain;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.GetAmmenities
{
    public record GetAmmenitiesQuery()
          : IQuery<GetAmmenitiesResult>;

    public record GetAmmenitiesResult(
        List<AmenityResponse> Items
    );
    public class GetAmenitiesHandler
       : IQueryHandler<GetAmmenitiesQuery, GetAmmenitiesResult>
    {
        private readonly IRepository<Amenity> _repository;

        public GetAmenitiesHandler(IRepository<Amenity> repository)
        {
            _repository = repository;
        }

        public async Task<GetAmmenitiesResult> Handle(
            GetAmmenitiesQuery request,
            CancellationToken cancellationToken)
        {
            var query = _repository.GetAllAsQueryable();

            var items = await query
                .ProjectToType<AmenityResponse>()
                .ToListAsync(cancellationToken);

            return new GetAmmenitiesResult(items);
        }
    }
}
