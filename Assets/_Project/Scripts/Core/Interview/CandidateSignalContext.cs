using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Контекст кандидата, нужный для подбора сигнала по чертам и честности ответа.
    /// </summary>
    public readonly struct CandidateSignalContext
    {
        public CandidateSignalContext(IReadOnlyList<string> traitIds, bool isLying)
        {
            TraitIds = traitIds ?? Array.Empty<string>();
            IsLying = isLying;
        }

        public IReadOnlyList<string> TraitIds { get; }

        public bool IsLying { get; }
    }
}
