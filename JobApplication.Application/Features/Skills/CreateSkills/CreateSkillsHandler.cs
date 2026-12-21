using FluentValidation;
using JobApplication.Application.Features.Skills;
using JobApplication.Application.Features.Skills.DTOs;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using JobApplication.Domain.Factories;
using JobApplication.Domain.Entities;
using MediatR;

namespace JobApplication.Application.Features.Skills
{
    public sealed class CreateSkillsHandler : IRequestHandler<CreateSkillsCommand, GenericResult<CreateSkillsResponseDTO>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService userService;
        private readonly IApplicationCache cache;
        private readonly IModelFactory modelFactory;

        public CreateSkillsHandler(IUnitOfWork unitOfWork,
                                   ICurrentUserService userService,
                                   IApplicationCache cache,
                                   IModelFactory modelFactory)
        {
            this.unitOfWork = unitOfWork;
            this.userService = userService;
            this.cache = cache;
            this.modelFactory = modelFactory;
        }
        async Task<GenericResult<CreateSkillsResponseDTO>> IRequestHandler<CreateSkillsCommand, GenericResult<CreateSkillsResponseDTO>>.Handle(CreateSkillsCommand request, CancellationToken cancellationToken)
        {
            var userId =userService.UserId();
            if (userId == default)
                return await Result.FailureAsync<CreateSkillsResponseDTO>("Authentication is required.");
             
            IGenericRepository<Skill> instance = unitOfWork.Repository<Skill>()!;

            //. removing the right , left spaces for the inputing value of the name 
            var normalizedName = request.requestDTO.Name.Trim();
            bool validatingDuplicateValue = await instance
                        .AnyAsync(predicate: skill => skill.NormalizedName.ToLower() == normalizedName.ToLower() &&
                                                    skill.IsActive &&
                                                    !skill.IsArchived &&
                                                    !skill.IsDeleted
                                                    , cancellationToken);
            if (validatingDuplicateValue)
                return await Result.FailureAsync<CreateSkillsResponseDTO>("Skill is already exist. ");

            var skill = modelFactory.CreateSkill(
                normalizedName,
                request.requestDTO.Description,
                request.requestDTO.SkillCategoryId,
                userId.ToString(),
                userService.UserIP());

            await instance.AddAsync(skill, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await cache.InvalidateAsync("Skills:", cancellationToken); //. try to review the prefix yasta 

            return await Result.SuccessAsync<CreateSkillsResponseDTO>(new CreateSkillsResponseDTO
            {
                Name = request.requestDTO.Name,
                Description = request.requestDTO.Description
            });
        }
    }

    public class CreateSkillCommandValidator : AbstractValidator<CreateSkillsRequestDTO>
    {
        public CreateSkillCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);

            RuleFor(x => x.SkillCategoryId)
                .NotEmpty()
                .WithMessage("Skill Category Id is required. ");
        }
    }
}
