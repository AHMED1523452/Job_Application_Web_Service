using FluentValidation;
using JobApplication.Application.Features.Candidate;

namespace JobApplication.Application.Features.Candidate
{
    public class GetCandidateByIdQueryValidator : AbstractValidator<GetCandidateByIdQuery>
    {
        public GetCandidateByIdQueryValidator() => RuleFor(x => x.Id).NotEmpty();
    }
}
