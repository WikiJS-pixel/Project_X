using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Контекст кандидата, нужный для подбора ответа: черты, честность и мотивация.
    /// </summary>
    public readonly struct CandidateSignalContext
    {
        public CandidateSignalContext(IReadOnlyList<string> traitIds, bool isLying, Motivation? motivation = null)
        {
            TraitIds = traitIds ?? Array.Empty<string>();
            IsLying = isLying;
            Motivation = motivation;
        }

        public IReadOnlyList<string> TraitIds { get; }

        public bool IsLying { get; }

        /// <summary>null — мотивация неизвестна, ответы по ней не подбираются.</summary>
        public Motivation? Motivation { get; }
    }
}
