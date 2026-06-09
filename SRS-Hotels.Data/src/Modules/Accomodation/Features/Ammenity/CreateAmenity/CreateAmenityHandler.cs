using FluentValidation;
using SRS_Hotels.Data.src.BuildingBlocks.Abstractions;
using SRS_Hotels.Data.src.Modules.Accomodation.Domain;

namespace SRS_Hotels.Data.src.Modules.Accomodation.Features.Ammenity.CreateAmmenity
{
    public record CreateAmenityCommand(string Name)
      : ICommand<CreateAmenityResult>;
    public record CreateAmenityResult(
       Guid Id,
       string Name,
       bool IsAvailable
   );
    public class CreateAmenityHandler
        : ICommandHandler<CreateAmenityCommand, CreateAmenityResult>
    {
        private readonly IRepository<Amenity> _repository;

        public CreateAmenityHandler(IRepository<Amenity> repository)
        {
            _repository = repository;
        }

        public async Task<CreateAmenityResult> Handle(
            CreateAmenityCommand request,
            CancellationToken cancellationToken)
        {
            var amenity = new Amenity
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                IsAvailable = true
            };

            await _repository.AddAsync(amenity);

            return new CreateAmenityResult(
                amenity.Id,
                amenity.Name,
                amenity.IsAvailable
            );
        }
    }

    public class CreateAmenityValidator : AbstractValidator<CreateAmenityCommand>
    {
        public CreateAmenityValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Amenity name is required")
                .MinimumLength(2)
                .MaximumLength(100);
        }
    }
}
