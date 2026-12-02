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

        [SerializeField] private ScreenRouter _router;
        [SerializeField] private SettingsApplier _settingsApplier;
        [SerializeField] private InterviewScreen _interviewScreen;

        // Пока нет ContentDatabase (F1), типы вопросов и сигналы черт задаём в Inspector.
        [SerializeField] private List<QuestionTypeDefinition> _questionTypes = new List<QuestionTypeDefinition>();
        [SerializeField] private List<TraitSignalsDefinition> _traitSignals = new List<TraitSignalsDefinition>();

        // Start, а не Awake: к этому моменту у всех экранов и роутера уже выполнился Awake.
        private void Start()
        {
            SettingsService settings = SettingsFactory.Create();
            _settingsApplier.Initialize(settings);

            // ВРЕМЕННО (до F1): кандидаты-заглушки, приведённые к IInterviewCandidate.
            List<StubCandidate> stubCandidates = StubInterviewData.CreateCandidates();
            var candidatesById = new Dictionary<string, StubCandidate>(stubCandidates.Count);
            var candidateIds = new List<string>(stubCandidates.Count);
            var viewCandidates = new List<IInterviewCandidate>(stubCandidates.Count);

            foreach (StubCandidate candidate in stubCandidates)
            {
                candidatesById[candidate.Id] = candidate;
                candidateIds.Add(candidate.Id);
                viewCandidates.Add(candidate);
            }

            IAnswerSource answerSource = CreateAnswerSource(candidatesById);

            var interview = new InterviewService(answerSource);
            interview.StartRound(StubInterviewData.VacancyId, candidateIds);

            _interviewScreen.Initialize(interview, _questionTypes, viewCandidates);

            // Роутер запомнит выбор и покажет экран, когда PanelRenderer загрузит разметку.
            _router.Show<InterviewScreen>();
        }

        private IAnswerSource CreateAnswerSource(IReadOnlyDictionary<string, StubCandidate> candidatesById)
        {
            if (_traitSignals == null || _traitSignals.Count == 0)
            {
                return new StubAnswerSource();
            }

            var random = new SeededRandom(DefaultInterviewSeed);

            return new SignalAnswerSource(
                _traitSignals,
                (candidateId, _) =>
                {
                    if (candidatesById.TryGetValue(candidateId, out StubCandidate candidate))
                    {
                        return new CandidateSignalContext(candidate.TraitIds, candidate.IsLying);
                    }

                    return new CandidateSignalContext(null, false);
                },
                random);
        }
    }
}