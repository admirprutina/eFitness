using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatConversations
{
    public class GetChatConversationsQueryHandler : IRequestHandler<GetChatConversationsQuery, IReadOnlyList<GetChatConversationsQueryDto>>
    {
        private readonly IAppDbContext _ctx;
        private readonly ICurrentUserService _currentUser;

        public GetChatConversationsQueryHandler(IAppDbContext ctx, ICurrentUserService currentUser)
        {
            _ctx = ctx;
            _currentUser = currentUser;
        }

        public async Task<IReadOnlyList<GetChatConversationsQueryDto>> Handle(GetChatConversationsQuery request, CancellationToken ct)
        {
            var currentUserId = _currentUser.GetUserId();
            var role = _currentUser.GetRole();

            if (role == "Member")
            {
                var myMemberId = await _ctx.Members.AsNoTracking()
                    .Where(m => m.UserId == currentUserId)
                    .Select(m => m.MemberId)
                    .SingleAsync(ct);

                var lastTimes = await _ctx.ChatMessages.AsNoTracking()
                    .Where(m => m.MemberId == myMemberId)
                    .GroupBy(m => new { m.MemberId, m.TrainerId })
                    .Select(g => new
                    {
                        g.Key.MemberId,
                        g.Key.TrainerId,
                        LastMessageAt = g.Max(x => x.SentAt)
                    })
                    .ToListAsync(ct);

                if (lastTimes.Count == 0)
                    return Array.Empty<GetChatConversationsQueryDto>();

                var maxDates = lastTimes.Select(x => x.LastMessageAt).Distinct().ToList();

                var candidateMessages = await _ctx.ChatMessages.AsNoTracking()
                    .Where(m => m.MemberId == myMemberId && maxDates.Contains(m.SentAt))
                    .Select(m => new
                    {
                        m.MemberId,
                        m.TrainerId,
                        LastMessageAt = m.SentAt,
                        LastMessage = m.Content
                    })
                    .ToListAsync(ct);

                var lastMessages = lastTimes
                    .Select(lt => candidateMessages.FirstOrDefault(cm =>
                        cm.MemberId == lt.MemberId &&
                        cm.TrainerId == lt.TrainerId &&
                        cm.LastMessageAt == lt.LastMessageAt))
                    .Where(x => x != null)
                    .ToList();

                if (lastMessages.Count == 0)
                    return Array.Empty<GetChatConversationsQueryDto>();

                var threadStates = await _ctx.ChatThreadStates.AsNoTracking()
                    .Where(s => s.MemberId == myMemberId)
                    .ToListAsync(ct);

                var filtered = lastMessages
                    .Where(x =>
                    {
                        var state = threadStates.FirstOrDefault(s => s.MemberId == x!.MemberId && s.TrainerId == x.TrainerId);
                        if (state == null || state.MemberClearedAt == null) return true;
                        return x!.LastMessageAt > state.MemberClearedAt.Value;
                    })
                    .ToList();

                if (filtered.Count == 0)
                    return Array.Empty<GetChatConversationsQueryDto>();

                var trainerIds = filtered.Select(x => x!.TrainerId).Distinct().ToList();

                var unreadRaw = await _ctx.ChatMessages.AsNoTracking()
                    .Where(m =>
                        m.MemberId == myMemberId &&
                        trainerIds.Contains(m.TrainerId) &&
                        !m.IsRead &&
                        m.IsFromMember == false)
                    .Select(m => new { m.TrainerId, m.SentAt })
                    .ToListAsync(ct);

                var memberCutoffs = threadStates
                    .Where(s => s.MemberId == myMemberId && s.MemberClearedAt != null)
                    .ToDictionary(s => s.TrainerId, s => s.MemberClearedAt!.Value);

                var unreadCounts = unreadRaw
                    .Where(x =>
                    {
                        if (!memberCutoffs.TryGetValue(x.TrainerId, out var clearedAt))
                            return true;
                        return x.SentAt > clearedAt;
                    })
                    .GroupBy(x => x.TrainerId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var trainerPeers = await _ctx.Trainers.AsNoTracking()
                    .Where(t => trainerIds.Contains(t.TrainerId))
                    .Select(t => new { t.TrainerId, t.UserId })
                    .ToListAsync(ct);

                var peerUserIds = trainerPeers.Select(x => x.UserId).Distinct().ToList();

                var users = await _ctx.Users.AsNoTracking()
                    .Where(u => peerUserIds.Contains(u.UserId))
                    .Select(u => new { u.UserId, u.FirstName, u.LastName })
                    .ToListAsync(ct);

                var result = filtered
                    .Select(x =>
                    {
                        var peerUserId = trainerPeers.First(tp => tp.TrainerId == x!.TrainerId).UserId;
                        var user = users.First(u => u.UserId == peerUserId);

                        return new GetChatConversationsQueryDto
                        {
                            MemberId = x!.MemberId,
                            TrainerId = x.TrainerId,
                            PeerUserId = peerUserId,
                            PeerFullName = user.FirstName + " " + user.LastName,
                            PeerRole = "Trainer",
                            LastMessage = x.LastMessage,
                            LastMessageAt = x.LastMessageAt,
                            UnreadCount = unreadCounts.TryGetValue(x.TrainerId, out var cnt) ? cnt : 0
                        };
                    })
                    .OrderByDescending(x => x.LastMessageAt)
                    .ToList();

                return result;
            }

            if (role == "Trainer")
            {
                var myTrainerId = await _ctx.Trainers.AsNoTracking()
                    .Where(t => t.UserId == currentUserId)
                    .Select(t => t.TrainerId)
                    .SingleAsync(ct);

                var lastTimes = await _ctx.ChatMessages.AsNoTracking()
                    .Where(m => m.TrainerId == myTrainerId)
                    .GroupBy(m => new { m.MemberId, m.TrainerId })
                    .Select(g => new
                    {
                        g.Key.MemberId,
                        g.Key.TrainerId,
                        LastMessageAt = g.Max(x => x.SentAt)
                    })
                    .ToListAsync(ct);

                if (lastTimes.Count == 0)
                    return Array.Empty<GetChatConversationsQueryDto>();

                var maxDates = lastTimes.Select(x => x.LastMessageAt).Distinct().ToList();

                var candidateMessages = await _ctx.ChatMessages.AsNoTracking()
                    .Where(m => m.TrainerId == myTrainerId && maxDates.Contains(m.SentAt))
                    .Select(m => new
                    {
                        m.MemberId,
                        m.TrainerId,
                        LastMessageAt = m.SentAt,
                        LastMessage = m.Content
                    })
                    .ToListAsync(ct);

                var lastMessages = lastTimes
                    .Select(lt => candidateMessages.FirstOrDefault(cm =>
                        cm.MemberId == lt.MemberId &&
                        cm.TrainerId == lt.TrainerId &&
                        cm.LastMessageAt == lt.LastMessageAt))
                    .Where(x => x != null)
                    .ToList();

                if (lastMessages.Count == 0)
                    return Array.Empty<GetChatConversationsQueryDto>();

                var threadStates = await _ctx.ChatThreadStates.AsNoTracking()
                    .Where(s => s.TrainerId == myTrainerId)
                    .ToListAsync(ct);

                var filtered = lastMessages
                    .Where(x =>
                    {
                        var state = threadStates.FirstOrDefault(s => s.MemberId == x!.MemberId && s.TrainerId == x.TrainerId);
                        if (state == null || state.TrainerClearedAt == null) return true;
                        return x!.LastMessageAt > state.TrainerClearedAt.Value;
                    })
                    .ToList();

                if (filtered.Count == 0)
                    return Array.Empty<GetChatConversationsQueryDto>();

                var memberIds = filtered.Select(x => x!.MemberId).Distinct().ToList();

                var unreadRaw = await _ctx.ChatMessages.AsNoTracking()
                    .Where(m =>
                        m.TrainerId == myTrainerId &&
                        memberIds.Contains(m.MemberId) &&
                        !m.IsRead &&
                        m.IsFromMember == true)
                    .Select(m => new { m.MemberId, m.SentAt })
                    .ToListAsync(ct);

                var trainerCutoffs = threadStates
                    .Where(s => s.TrainerId == myTrainerId && s.TrainerClearedAt != null)
                    .ToDictionary(s => s.MemberId, s => s.TrainerClearedAt!.Value);

                var unreadCounts = unreadRaw
                    .Where(x =>
                    {
                        if (!trainerCutoffs.TryGetValue(x.MemberId, out var clearedAt))
                            return true;
                        return x.SentAt > clearedAt;
                    })
                    .GroupBy(x => x.MemberId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var memberPeers = await _ctx.Members.AsNoTracking()
                    .Where(m => memberIds.Contains(m.MemberId))
                    .Select(m => new { m.MemberId, m.UserId })
                    .ToListAsync(ct);

                var peerUserIds = memberPeers.Select(x => x.UserId).Distinct().ToList();

                var users = await _ctx.Users.AsNoTracking()
                    .Where(u => peerUserIds.Contains(u.UserId))
                    .Select(u => new { u.UserId, u.FirstName, u.LastName })
                    .ToListAsync(ct);

                var result = filtered
                    .Select(x =>
                    {
                        var peerUserId = memberPeers.First(mp => mp.MemberId == x!.MemberId).UserId;
                        var user = users.First(u => u.UserId == peerUserId);

                        return new GetChatConversationsQueryDto
                        {
                            MemberId = x!.MemberId,
                            TrainerId = x.TrainerId,
                            PeerUserId = peerUserId,
                            PeerFullName = user.FirstName + " " + user.LastName,
                            PeerRole = "Member",
                            LastMessage = x.LastMessage,
                            LastMessageAt = x.LastMessageAt,
                            UnreadCount = unreadCounts.TryGetValue(x.MemberId, out var cnt) ? cnt : 0
                        };
                    })
                    .OrderByDescending(x => x.LastMessageAt)
                    .ToList();

                return result;
            }

            throw new InvalidOperationException("Only Member or Trainer can load chat conversations.");
        }
    }
}
