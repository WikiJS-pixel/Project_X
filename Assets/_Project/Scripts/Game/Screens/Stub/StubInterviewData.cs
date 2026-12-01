using System.Collections.Generic;

namespace MonstrInvest.Game
{
    /// <summary>ВРЕМЕННО (до F1): четыре кандидата-заглушки. Последний без прошлой работы.</summary>
    public static class StubInterviewData
    {
        public const string VacancyId = "vacancy_sales";

        public static List<StubCandidate> CreateCandidates()
        {
            return new List<StubCandidate>
            {
                new StubCandidate("cand_0001", true),
                new StubCandidate("cand_0002", true),
                new StubCandidate("cand_0003", true),
                new StubCandidate("cand_0004", false),
            };
        }
    }
}
