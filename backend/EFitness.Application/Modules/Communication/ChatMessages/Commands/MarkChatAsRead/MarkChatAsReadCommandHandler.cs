using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.ChatMessages.Commands.MarkChatAsRead
{
    public sealed class MarkChatAsReadCommandHandler : IRequestHandler<MarkChatAsReadCommand, Unit>
    {
        private readonly IAppDbContext _ctx;
        private readonly ICurrentUserService _currentUser;

        public MarkChatAsReadCommandHandler(IAppDbContext ctx, ICurrentUserService currentUser)
        {
            _ctx = ctx;
            _currentUser = currentUser;
        }

        public async Task<Unit> Handle(MarkChatAsReadCommand request, CancellationToken ct)
        {
            var role = _currentUser.GetRole();

            var state = await _ctx.ChatThreadStates
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.MemberId == request.MemberId && s.TrainerId == request.TrainerId, ct);

            if (role == "Member")
            {
                var clearedAt = state?.MemberClearedAt;

                var messages = await _ctx.ChatMessages
                    .Where(m =>
                        m.MemberId == request.MemberId &&
                        m.TrainerId == request.TrainerId &&
                        !m.IsRead &&
                        m.IsFromMember == false &&
                        (clearedAt == null || m.SentAt > clearedAt))
                    .ToListAsync(ct);

                foreach (var m in messages)
                    m.IsRead = true;

                await _ctx.SaveChangesAsync(ct);
                return Unit.Value;
            }

            if (role == "Trainer")
            {
                var clearedAt = state?.TrainerClearedAt;

                var messages = await _ctx.ChatMessages
                    .Where(m =>
                        m.MemberId == request.MemberId &&
                        m.TrainerId == request.TrainerId &&
                        !m.IsRead &&
                        m.IsFromMember == true &&
                        (clearedAt == null || m.SentAt > clearedAt))
                    .ToListAsync(ct);

                foreach (var m in messages)
                    m.IsRead = true;

                await _ctx.SaveChangesAsync(ct);
                return Unit.Value;
            }

            throw new InvalidOperationException("Only Member or Trainer can mark messages as read.");
        }
    }
}
