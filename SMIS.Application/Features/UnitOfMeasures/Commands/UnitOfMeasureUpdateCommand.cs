using MediatR;
using SMIS.Application.Common.Response;
using SMIS.Application.DTO.UnitOfMeasures;
using SMIS.Application.Repositories.UnitOfMeasures;
using SMIS.Application.Services;
using SMIS.Application.Mappings;

namespace SMIS.Application.Features.UnitOfMeasures.Commands
{
    public record UnitOfMeasureUpdateCommand(string Id, UnitOfMeasureCreateDto UnitOfMeasureCreateDto)
        : IRequest<Result<UnitOfMeasureDto>>;

    internal sealed class
        UnitOfMeasureUpdateCommandHandler : IRequestHandler<UnitOfMeasureUpdateCommand, Result<UnitOfMeasureDto>>
    {
        private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
        private readonly IApplicationDbContext _db;

        public UnitOfMeasureUpdateCommandHandler(
            IApplicationDbContext db,
            IUnitOfMeasureRepository unitOfMeasureRepository
        )
        {
            _db = db;
            _unitOfMeasureRepository = unitOfMeasureRepository;
        }

        public async Task<Result<UnitOfMeasureDto>> Handle(
            UnitOfMeasureUpdateCommand request,
            CancellationToken cancellationToken
        )
        {
            var entity = await _unitOfMeasureRepository.GetByIdAsync(request.Id);
            if (entity == null)
            {
                return Result<UnitOfMeasureDto>.NotFound(nameof(UnitOfMeasureDto.Id));
            }

            var input = request.UnitOfMeasureCreateDto;
            var conflict = await UnitOfMeasureCommandRules.CheckDuplicateAsync(
                _db, entity.Id, input.Name, input.Symbol, cancellationToken);
            if (conflict is not null) return conflict;
            UnitOfMeasureCommandRules.Apply(
                entity,
                input.Name,
                input.Symbol,
                input.Description);
            entity.ClearClientModificationMetadata();

            await _db.SaveChangesAsync(cancellationToken);

            var dto = entity.ToDto();
            return Result<UnitOfMeasureDto>.Success(dto);
        }
    }
}