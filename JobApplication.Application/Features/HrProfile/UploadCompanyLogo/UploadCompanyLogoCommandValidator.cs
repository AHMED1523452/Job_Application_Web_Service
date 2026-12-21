using FluentValidation;
using JobApplication.Application.Features.HrProfile;

namespace JobApplication.Application.Features.HrProfile
{
    public class UploadCompanyLogoCommandValidator : AbstractValidator<UploadCompanyLogoCommand>
    {
        public UploadCompanyLogoCommandValidator()
        {
            RuleFor(x => x.LogoFile)
                .NotNull().WithMessage("Logo file is required.")
                .Must(f => f.Length > 0).WithMessage("Logo file cannot be empty.");
        }
    }
}
