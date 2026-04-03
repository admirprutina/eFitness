using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetHistory
{
    public class GetChatHistoryQueryHandler : IRequestHandler<GetChatHistoryQuery, IReadOnlyList<GetChatHistoryQueryDto>>
    {
        private readonly IAppDbContext _ctx;
        private readonly ICurrentUserService _currentUser;

        public GetChatHistoryQueryHandler(IAppDbContext ctx, ICurrentUserService currentUser)
        {
            _ctx = ctx;
            _currentUser = currentUser;
        }

        public async Task<IReadOnlyList<GetChatHistoryQueryDto>> Handle(GetChatHistoryQuery request, CancellationToken ct)
        {
            var userId = _currentUser.GetUserId();
            var role = _currentUser.GetRole();

            if (role != "Member" && role != "Trainer")
                throw new InvalidOperationException("Only Member or Trainer can load chat history.");

            if (role == "Member")
            {
                var myMemberId = await _ctx.Members
                    .AsNoTracking()
                    .Where(m => m.UserId == userId)
                    .Select(m => m.MemberId)
                    .SingleAsync(ct);

                if (myMemberId != request.MemberId)
                    throw new UnauthorizedAccessException("You are not allowed to load this chat history.");
            }
            else 
            {
                var myTrainerId = await _ctx.Trainers
                    .AsNoTracking()
                    .Where(t => t.UserId == userId)
                    .Select(t => t.TrainerId)
                    .SingleAsync(ct);

                if (myTrainerId != request.TrainerId)
                    throw new UnauthorizedAccessException("You are not allowed to load this chat history.");
            }

            var state = await _ctx.ChatThreadStates
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.MemberId == request.MemberId && x.TrainerId == request.TrainerId, ct);

            DateTime? cutoff = null;

            if (state is not null)
            {
                cutoff = role == "Member"
                    ? state.MemberClearedAt
                    : state.TrainerClearedAt;
            }

            var query = _ctx.ChatMessages
                .AsNoTracking()
                .Where(m => m.MemberId == request.MemberId && m.TrainerId == request.TrainerId);

            if (cutoff.HasValue)
            {
                query = query.Where(m => m.SentAt > cutoff.Value);
            }

            var messages = await query
                .OrderBy(m => m.SentAt)
                .Select(m => new GetChatHistoryQueryDto
                {
                    MessageId = m.MessageId,
                    MemberId = m.MemberId,
                    TrainerId = m.TrainerId,
                    Content = m.Content,
                    SentAt = m.SentAt,
                    IsFromMember = m.IsFromMember,
                    IsRead = m.IsRead
                })
                .ToListAsync(ct);

            return messages;
        }
    }
}
