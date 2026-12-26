using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        [SerializeField] private BriefingScreen _briefingScreen;
        [SerializeField] private MonthReportScreen _monthReportScreen;

        // Пока нет ContentDatabase, контент задаём в Inspector.
        [SerializeField] private List<QuestionTypeDefinition> _questionTypes = new List<QuestionTypeDefinition>();
        [SerializeField] private List<TraitSignalsDefinition> _traitSignals = new List<TraitSignalsDefinition>();
        [SerializeField] private List<SpeciesDefinition> _species = new List<SpeciesDefinition>();

        [Tooltip("Все должности игры в порядке найма. Раунд собеседований пока всегда идёт на первую.")]
        [SerializeField] private List<VacancyDefinition> _vacancies = new List<VacancyDefinition>();

        private GameCalendar _calendar;
        private CompanyService _company;
        private GameFlow _flow;

        // Start, а не Awake: к этому моменту у всех экранов и роутера уже выполнился Awake.
        private void Start()
        {
            SettingsService settings = SettingsFactory.Create();
            _settingsApplier.Initialize(settings);

            if (_traitSignals == null || _traitSignals.Count == 0)
            {
                throw new InvalidOperationException("У Bootstrap не заданы сигналы черт (Trait Signals): без них ответы кандидатов не собрать.");
            }

            if (_vacancies == null || _vacancies.Count == 0)
            {
                throw new InvalidOperationException("У Bootstrap не заданы должности (Vacancies).");
            }

            StartInterviewRound(_vacancies[0]);
            StartGame();
        }

        private void OnDestroy()
        {
            if (_flow != null)
            {
                _flow.GameLost -= OnGameLost;
                _flow.Dispose();
            }
        }

        private void StartGame()
        {
            _calendar = new GameCalendar(PrototypeBalance.WeeksPerMonth, PrototypeBalance.MonthsPerStage);
            _company = CompanyService.CreateNew(
                _calendar,
                PrototypeBalance.StartCash,
                PrototypeBalance.StartMorale,
                PrototypeBalance.StartReputation,
                PrototypeBalance.StartBossTrust);

            var workforce = new CompanyWorkforce(_company.State, _vacancies, CollectTraits());
            var monthCycle = new MonthCycleService(
                _calendar,
                _company,
                workforce,
                PrototypeBalance.CreateEconomyParameters(),
                PrototypeBalance.CreateMonthGoals());

            _flow = new GameFlow(_router, _company, monthCycle, _briefingScreen, _monthReportScreen, _vacancies);
            _flow.GameLost += OnGameLost;

            // Роутер запомнит экран и покажет его, когда PanelRenderer загрузит разметку.
            _flow.Start();
        }

        // У каждой черты ровно один ассет сигналов, поэтому отдельный список черт в Inspector не нужен.
        private List<TraitDefinition> CollectTraits()
        {
            var traits = new List<TraitDefinition>(_traitSignals.Count);

            foreach (TraitSignalsDefinition signals in _traitSignals)
            {
                traits.Add(signals.Trait);
            }

            return traits;
        }

        // Временно: отдельного экрана поражения пока нет.
        private void OnGameLost(DefeatReason reason)
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

#if UNITY_EDITOR
        // Пока нет экранов найма и событий, месяц заканчивается отсюда: меню компонента Bootstrap в режиме Play.
        [ContextMenu("Отладка: закончить месяц")]
        private void DebugEndMonth()
        {
            if (_company == null)
            {
                Debug.LogWarning("Месяц можно закончить только в режиме Play.");
                return;
            }

            bool monthEnded;

            do
            {
                monthEnded = _calendar.IsLastWeekOfMonth(_company.State.Week);
                _company.EndWeek();
            }
            while (!monthEnded);
        }
#endif

        private void StartInterviewRound(VacancyDefinition vacancy)
        {
            var generator = new CandidateGenerator(DefaultInterviewSeed, _species);
            IReadOnlyList<Core.Candidate> candidates = generator.Generate(vacancy, FirstRoundNumber);

            var factory = new InterviewCandidateFactory(_species, vacancy);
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
            interview.StartRound(vacancy.Id, candidateIds);

            _interviewScreen.Initialize(interview, _questionTypes, viewCandidates);
        }
    }
}