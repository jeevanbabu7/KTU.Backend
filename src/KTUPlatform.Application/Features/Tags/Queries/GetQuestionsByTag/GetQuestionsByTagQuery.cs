using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Tags.Queries.GetQuestionsByTag;

public class GetQuestionsByTagQuery : IRequest<Result<List<QuestionDto>>>
{
    public string TagName { get; set; } = string.Empty;
}
