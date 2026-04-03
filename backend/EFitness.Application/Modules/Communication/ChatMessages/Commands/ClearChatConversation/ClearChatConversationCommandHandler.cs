using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities.Communication;
using MediatR;
using Microsoft.EntityFrameworkCore;
using EFitness.Application.Abstractions;

namespace EFitness.Application.Modules.Communication.ChatMessages.Commands.ClearChatConversation
{
    public sealed class ClearChatConversationCommandHandler : IRequestHandler<ClearChatConversationCommand, Unit>
    {
        private readonly IAppDbContext _ctx;
        private readonly ICurrentUserService _currentUser;

        public ClearChatConversationCommandHandler(IAppDbContext ctx, ICurrentUserService currentUser)
        {
            _ctx = ctx;
            _currentUser = currentUser;
        }

        public async Task<Unit> Handle(ClearChatConversationCommand request, CancellationToken ct)
        {
            var userId = _currentUser.GetUserId();
            var role = _currentUser.GetRole();

            if (role != "Member" && role != "Trainer")
                throw new InvalidOperationException("Only Member or Trainer can clear chat conversation.");

            if (role == "Member")
            {
                var myMemberId = await _ctx.Members
                    .AsNoTracking()
                    .Where(m => m.UserId == userId)
                    .Select(m => m.MemberId)
                    .SingleAsync(ct);

                if (myMemberId != request.MemberId)
                    throw new UnauthorizedAccessException("You are not allowed to clear this conversation.");
            }
            else 
            {
                var myTrainerId = await _ctx.Trainers
                    .AsNoTracking()
                    .Where(t => t.UserId == userId)
                    .Select(t => t.TrainerId)
                    .SingleAsync(ct);

                if (myTrainerId != request.TrainerId)
                    throw new UnauthorizedAccessException("You are not allowed to clear this conversation.");
            }

            var state = await _ctx.ChatThreadStates
                .SingleOrDefaultAsync(x => x.MemberId == request.MemberId && x.TrainerId == request.TrainerId, ct);

            if (state is null)
            {
                state = new ChatThreadStateEntity
                {
                    MemberId = request.MemberId,
                    TrainerId = request.TrainerId
                };

                _ctx.ChatThreadStates.Add(state);
            }

            var now = DateTime.UtcNow;

            if (role == "Member")
                state.MemberClearedAt = now;
            else
                state.TrainerClearedAt = now;

            await _ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
