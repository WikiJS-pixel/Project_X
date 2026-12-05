using System.Collections.Generic;
using UnityEngine;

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
                new StubCandidate(
                    id: "cand_0001",
                    hasPreviousJob: true,
                    traitIds: new[] { "trait_conflict" },
                    isLying: true,
                    portraitPlaceholderColor: new Color(0.68f, 0.25f, 0.25f),
                    answerArguments: CreateArgs("Влад", "Вампир", "Ночной склеп", "Sales", "120")),
                new StubCandidate(
                    id: "cand_0002",
                    hasPreviousJob: true,
                    traitIds: new[] { "trait_optimist_liar" },
                    isLying: true,
                    portraitPlaceholderColor: new Color(0.28f, 0.52f, 0.78f),
                    answerArguments: CreateArgs("Гриша", "Зомби", "Склад №3", "Sales", "100")),
                new StubCandidate(
                    id: "cand_0003",
                    hasPreviousJob: true,
                    traitIds: new[] { "trait_pedant" },
                    isLying: false,
                    portraitPlaceholderColor: new Color(0.32f, 0.62f, 0.44f),
                    answerArguments: CreateArgs("Павел", "Призрак", "Архив Тьмы", "Sales", "110")),
                new StubCandidate(
                    id: "cand_0004",
                    hasPreviousJob: false,
                    traitIds: new[] { "trait_technophobe" },
                    isLying: false,
                    portraitPlaceholderColor: new Color(0.76f, 0.58f, 0.24f),
                    answerArguments: CreateArgs("Вольф", "Оборотень", "—", "Sales", "95")),
            };
        }

        private static Dictionary<string, object> CreateArgs(
            string name,
            string species,
            string lastCompany,
            string vacancy,
            string salary)
        {
            return new Dictionary<string, object>
            {
                ["name"] = name,
                ["species"] = species,
                ["lastCompany"] = lastCompany,
                ["vacancy"] = vacancy,
                ["salary"] = salary,
            };
        }
    }
}