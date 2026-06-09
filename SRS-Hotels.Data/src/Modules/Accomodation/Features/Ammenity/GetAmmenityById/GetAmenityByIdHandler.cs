using BuildingBlocks.Exceptions;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;
using SRS_Hotels.Data.src.BuildingBlocks.Abstractions;
using SRS_Hotels.Data.src.Modules.Accomodation.Domain;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.GetAmmenityById
{
    public record GetAmmenityByIdQuery(Guid Id)
     : IQuery<GetAmmenityByIdResult>;

    public record GetAmmenityByIdResult(
      AmenityByIdResponse Amenity
  );

    public class GetAmenityByIdHandler
       : IQueryHandler<GetAmmenityByIdQuery, GetAmmenityByIdResult>
    {
        private readonly IRepository<Amenity> _repository;

        public GetAmenityByIdHandler(IRepository<Amenity> repository)
        {
            _repository = repository;
        }

        public async Task<GetAmmenityByIdResult> Handle(
            GetAmmenityByIdQuery request,
            CancellationToken cancellationToken)
        {
            var amenity = await _repository
                .GetAllAsQueryable()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (amenity is null)
                throw new NotFoundException("Amenity not found");

            var response = amenity.Adapt<AmenityByIdResponse>();

            return new GetAmmenityByIdResult(response);
        }
    }

    public class GetAmmenityByIdValidator : AbstractValidator<GetAmmenityByIdQuery>
    {
        public GetAmmenityByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Amenity Id is required");
        }
    }
}
