using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Enums;
using MediatR;

namespace KTUPlatform.Application.Features.Notes.Commands.VoteNote;

public record VoteNoteCommand(Guid NoteId, VoteType VoteType) : IRequest<Result<Unit>>;
