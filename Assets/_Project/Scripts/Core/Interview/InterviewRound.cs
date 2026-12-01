using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Состояние раунда собеседований. Меняет его только InterviewService, остальные читают.
    /// </summary>
    [Serializable]
    public sealed class InterviewRound
    {
        public string VacancyId;
        public List<string> CandidateIds = new List<string>();

        /// <summary>Размер общего пула слотов на раунд.</summary>
        public int SlotsTotal;

        public int SlotsLeft;

        public List<NoteEntry> Notes = new List<NoteEntry>();
    }
}
