using System;
using System.Collections.Generic;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Собирает для экрана собеседования всё, что нужно показать про Candidate:
    /// резюме, цвет портрета и подстановки для текстов ответов.
    /// </summary>
    public sealed class InterviewCandidateFactory
    {
        // Имена подстановок в текстах ответов (Docs/data-model.md, раздел 7).
        private const string NameArgument = "name";
        private const string SpeciesArgument = "species";
        private const string LastCompanyArgument = "lastCompany";
        private const string VacancyArgument = "vacancy";
        private const string SalaryArgument = "salary";
        private const string MinSalaryArgument = "minSalary";

        private const string EmptyValue = "—";

        private readonly Dictionary<string, SpeciesDefinition> _speciesById = new Dictionary<string, SpeciesDefinition>();
        private readonly VacancyDefinition _vacancy;

        public InterviewCandidateFactory(IReadOnlyList<SpeciesDefinition> species, VacancyDefinition vacancy)
        {
            if (species == null)
            {
                throw new ArgumentNullException(nameof(species));
            }

            _vacancy = vacancy ?? throw new ArgumentNullException(nameof(vacancy));

            foreach (SpeciesDefinition definition in species)
            {
                _speciesById[definition.Id] = definition;
            }
        }

        public CandidateInterviewAdapter Create(Core.Candidate candidate)
        {
            if (candidate == null)
            {
                throw new ArgumentNullException(nameof(candidate));
            }

            if (!_speciesById.TryGetValue(candidate.SpeciesId, out SpeciesDefinition species))
            {
                throw new InvalidOperationException($"Нет вида {candidate.SpeciesId} для кандидата {candidate.Id}.");
            }

            if (candidate.VacancyId != _vacancy.Id)
            {
                throw new InvalidOperationException($"Кандидат {candidate.Id} подан на {candidate.VacancyId}, а раунд идёт на {_vacancy.Id}.");
            }

            ResumeData resume = ResumeData.From(candidate, species.NameKey, _vacancy.NameKey);

            var arguments = new Dictionary<string, object>
            {
                [NameArgument] = new LocalizedArgument(UiText.ContentTable, candidate.NameKey),
                [SpeciesArgument] = new LocalizedArgument(UiText.ContentTable, species.NameKey),
                [VacancyArgument] = new LocalizedArgument(UiText.ContentTable, _vacancy.NameKey),
                [LastCompanyArgument] = candidate.HasPreviousJob
                    ? new LocalizedArgument(UiText.ContentTable, candidate.LastCompanyKey)
                    : (object)EmptyValue,
                [SalaryArgument] = candidate.ExpectedSalary,
                // Только для ответов честного кандидата на зарплатный вопрос (Р-44).
                [MinSalaryArgument] = candidate.MinSalary,
            };

            return new CandidateInterviewAdapter(candidate, species.PlaceholderColor, arguments, resume);
        }
    }
}
