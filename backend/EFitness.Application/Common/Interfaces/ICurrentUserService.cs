using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Common.Interfaces
{
    public interface ICurrentUserService
    {
        int GetUserId();
        string GetRole();
    }
}

