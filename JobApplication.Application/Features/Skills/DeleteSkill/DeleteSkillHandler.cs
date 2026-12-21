using FluentValidation;
using JobApplication.Application.Features.Skills;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using JobApplication.Domain.Entities;
using MediatR;

namespace JobApplication.Application.Features.Skills
{
    public sealed class DeleteSkillHandler : IRequestHandler<DeleteSkillCommand, GenericResult<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService userService;
        private readonly IApplicationCache cache;

        public DeleteSkillHandler(IUnitOfWork unitOfWork,
                                  ICurrentUserService userService,
                                  IApplicationCache cache)
        {
            this.unitOfWork = unitOfWork;
            this.userService = userService;
            this.cache = cache;
        }
        public async Task<GenericResult<string>> Handle(DeleteSkillCommand request, CancellationToken cancellationToken)
        {
            var userId = userService.GetCurrentUserIdOrNull();
            if (userId is null) return await Result.FailureAsync<string>("Authentication is required. ");

            IGenericRepository<Skill> instance = unitOfWork.Repository<Skill>();
            if (instance is null) throw new ArgumentNullException(nameof(instance));

            var existingSkill = await instance.GetByIdAsyncWithTracking(predicate: op => op.Id == request.Id &&
                                                                                     op.IsActive &&
                                                                                     !op.IsArchived &&
                                                                                     !op.IsDeleted, cancellationToken);
            if (existingSkill is null)
                return await Result.FailureAsync<string>(message: "Skill not found");
            
            existingSkill.MarkArchived(userId.Value.ToString(), userService.UserIP());
            existingSkill.MarkDeleted(userId.Value.ToString(), userService.UserIP());

            await unitOfWork.SaveChangesAsync(cancellationToken); 
            await cache.InvalidateAsync("Skills:", cancellationToken);

            return await Result.SuccessAsync<string>("Skill had been removed. ");
        }
    }

    public class DeleteSkillCommandValidator : AbstractValidator<DeleteSkillCommand>
    {
        public DeleteSkillCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
