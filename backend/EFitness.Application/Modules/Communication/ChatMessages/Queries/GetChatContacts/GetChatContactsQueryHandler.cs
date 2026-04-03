using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatContacts
{
    public class GetChatContactsQueryHandler : IRequestHandler<GetChatContactsQuery, IReadOnlyList<GetChatContactsQueryDto>>
    {
        private readonly IAppDbContext _ctx;

        public GetChatContactsQueryHandler(IAppDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<IReadOnlyList<GetChatContactsQueryDto>> Handle(GetChatContactsQuery request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Role))
                throw new InvalidOperationException("User role is missing in token.");

            var allowedStatuses = new[] { "Active", "Accepted" };

            if (request.Role == "Member")
            {
                var myMemberId = await _ctx.Members
                    .AsNoTracking()
                    .Where(m => m.UserId == request.CurrentUserId)
                    .Select(m => m.MemberId)
                    .SingleAsync(ct);

                var contacts = await _ctx.TrainerAssignments
                    .AsNoTracking()
                    .Where(a => a.MemberId == myMemberId)
                    .Where(a => allowedStatuses.Contains(a.Status)) 
                    .Join(_ctx.Trainers.AsNoTracking(),
                        a => a.TrainerId,
                        t => t.TrainerId,
                        (a, t) => new { a.MemberId, a.TrainerId, TrainerUserId = t.UserId })
                    .Join(_ctx.Users.AsNoTracking(),
                        x => x.TrainerUserId,
                        u => u.UserId,
                        (x, u) => new GetChatContactsQueryDto
                        {
                            MemberId = x.MemberId,
                            TrainerId = x.TrainerId,
                            PeerUserId = u.UserId,
                            PeerFullName = (u.FirstName + " " + u.LastName).Trim(),
                            PeerRole = "Trainer"
                        })
                    .OrderBy(x => x.PeerFullName)
                    .ToListAsync(ct);

                return contacts;
            }

            if (request.Role == "Trainer")
            {
                var myTrainerId = await _ctx.Trainers
                    .AsNoTracking()
                    .Where(t => t.UserId == request.CurrentUserId)
                    .Select(t => t.TrainerId)
                    .SingleAsync(ct);

                var contacts = await _ctx.TrainerAssignments
                    .AsNoTracking()
                    .Where(a => a.TrainerId == myTrainerId)
                    .Where(a => allowedStatuses.Contains(a.Status)) 
                    .Join(_ctx.Members.AsNoTracking(),
                        a => a.MemberId,
                        m => m.MemberId,
                        (a, m) => new { a.MemberId, a.TrainerId, MemberUserId = m.UserId })
                    .Join(_ctx.Users.AsNoTracking(),
                        x => x.MemberUserId,
                        u => u.UserId,
                        (x, u) => new GetChatContactsQueryDto
                        {
                            MemberId = x.MemberId,
                            TrainerId = x.TrainerId,
                            PeerUserId = u.UserId,
                            PeerFullName = (u.FirstName + " " + u.LastName).Trim(),
                            PeerRole = "Member"
                        })
                    .OrderBy(x => x.PeerFullName)
                    .ToListAsync(ct);

                return contacts;
            }

            throw new InvalidOperationException("Only Member or Trainer can load chat contacts.");
        }
    }
}
