using JobApplication.Application.Patterns;
using MediatR;

namespace JobApplication.Application.Features.Jobs
{
    public sealed record RecordJobViewCommand(Guid Id) : IRequest<GenericResult<int>>;
}
