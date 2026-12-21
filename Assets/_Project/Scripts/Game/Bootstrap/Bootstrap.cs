using System;
using System.Collections.Generic;
using UnityEngine;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Сборщик сцены Game: единственное место, где создаются и связываются части игры.
    /// Правит только владелец F0b (см. Docs/data-model.md, раздел 13).
    /// </summary>
    public sealed class Bootstrap : MonoBehaviour
    {
        private const int DefaultInterviewSeed = 20260806;
        private const int FirstRoundNumber = 1;

        [SerializeField] private ScreenRouter _router;
        [SerializeField] private SettingsApplier _settingsApplier;
        [SerializeField] private InterviewScreen _interviewScreen;

        // Пока нет ContentDatabase, контент задаём в Inspector.
        [SerializeField] private List<QuestionTypeDefinition> _questionTypes = new List<QuestionTypeDefinition>();
        [SerializeField] private List<TraitSignalsDefinition> _traitSignals = new List<TraitSignalsDefinition>();
        [SerializeField] private List<SpeciesDefinition> _species = new List<SpeciesDefinition>();

        // Временно: должность раунда. Когда появится GameFlow (F6), её будет выбирать он.
        [SerializeField] private VacancyDefinition _vacancy;

        // Start, а не Awake: к этому моменту у всех экранов и роутера уже выполнился Awake.
        private void Start()
        {
            SettingsService settings = SettingsFactory.Create();
            _settingsApplier.Initialize(settings);

            if (_traitSignals == null || _traitSignals.Count == 0)
            {
                throw new InvalidOperationException("У Bootstrap не заданы сигналы черт (Trait Signals): без них ответы кандидатов не собрать.");
            }

            if (_vacancy == null)
            {
                throw new InvalidOperationException("У Bootstrap не задана должность раунда (Vacancy).");
            }

            var generator = new CandidateGenerator(DefaultInterviewSeed, _species);
            IReadOnlyList<Core.Candidate> candidates = generator.Generate(_vacancy, FirstRoundNumber);

            var factory = new InterviewCandidateFactory(_species, _vacancy);
            var adaptersById = new Dictionary<string, CandidateInterviewAdapter>(candidates.Count);
            var candidateIds = new List<string>(candidates.Count);
            var viewCandidates = new List<IInterviewCandidate>(candidates.Count);

            foreach (Core.Candidate candidate in candidates)
            {
                CandidateInterviewAdapter adapter = factory.Create(candidate);
                adaptersById[candidate.Id] = adapter;
                candidateIds.Add(candidate.Id);
                viewCandidates.Add(adapter);
            }

            // Правдивость ответа считается по пунктам резюме, которые проверяет вопрос (Р-28).
            var answerSource = new SignalAnswerSource(
                _traitSignals,
                (candidateId, questionType) => CandidateSignalContexts.Create(adaptersById[candidateId].Candidate, questionType),
                DefaultInterviewSeed);

            var interview = new InterviewService(answerSource);
            interview.StartRound(_vacancy.Id, candidateIds);

            _interviewScreen.Initialize(interview, _questionTypes, viewCandidates);

            // Роутер запомнит выбор и покажет экран, когда PanelRenderer загрузит разметку.
            _router.Show<InterviewScreen>();
        }
    }
}