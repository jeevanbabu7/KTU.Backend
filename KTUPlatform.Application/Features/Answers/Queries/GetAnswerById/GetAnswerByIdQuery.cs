using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Answers.Queries.GetAnswerById;

public class GetAnswerByIdQuery : IRequest<Result<AnswerDto>>
{
    public Guid AnswerId { get; set; }
}
