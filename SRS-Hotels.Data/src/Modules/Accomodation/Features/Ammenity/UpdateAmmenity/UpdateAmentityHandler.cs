using BuildingBlocks.Exceptions;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;
using SRS_Hotels.Data.src.BuildingBlocks.Abstractions;
using SRS_Hotels.Data.src.Modules.Accomodation.Domain;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.UpdateAmmenity
{
 
    public record UpdateAmmenityResult(
      Guid Id,
      string Name,
      bool IsAvailable
  );

    public record UpdateAmmenityCommand(
   Guid Id,
   string Name,
   bool IsAvailable
) : ICommand<UpdateAmmenityResult>;

    public class UpdateAmmenityHandler
         : ICommandHandler<UpdateAmmenityCommand, UpdateAmmenityResult>
    {
        private readonly IRepository<Amenity> _repository;

        public UpdateAmmenityHandler(IRepository<Amenity> repository)
        {
            _repository = repository;
        }

        public async Task<UpdateAmmenityResult> Handle(
            UpdateAmmenityCommand request,
            CancellationToken cancellationToken)
        {
            var amenity = await _repository
                .GetAllAsQueryable()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (amenity is null)
                throw new NotFoundException("Amenity not found");

            amenity.Name = request.Name;
            amenity.IsAvailable = request.IsAvailable;

            await _repository.UpdateAsync(amenity);

            return amenity.Adapt<UpdateAmmenityResult>();
        }
    }

    public class UpdateAmmenityValidator : AbstractValidator<UpdateAmmenityCommand>
    {
        public UpdateAmmenityValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Amenity Id is required");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required")
                .MinimumLength(2)
                .MaximumLength(100);
        }
    }
}
