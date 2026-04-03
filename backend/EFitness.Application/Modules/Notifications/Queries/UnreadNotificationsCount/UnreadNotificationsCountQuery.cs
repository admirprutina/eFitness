using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Notifications.Queries.UnreadNotificationsCount
{
    public sealed record UnreadNotificationsCountQuery : IRequest<int>;
}
