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
        [SerializeField] private ScreenRouter _router;
        [SerializeField] private SettingsApplier _settingsApplier;
        [SerializeField] private InterviewScreen _interviewScreen;

        // Пока нет ContentDatabase (F1), типы вопросов задаём в Inspector.
        [SerializeField] private List<QuestionTypeDefinition> _questionTypes = new List<QuestionTypeDefinition>();

        // Start, а не Awake: к этому моменту у всех экранов и роутера уже выполнился Awake.
        private void Start()
        {
            SettingsService settings = SettingsFactory.Create();
            _settingsApplier.Initialize(settings);

            // ВРЕМЕННО (до F1): кандидаты и ответы-заглушки.
            List<StubCandidate> candidates = StubInterviewData.CreateCandidates();
            var candidateIds = new List<string>();

            foreach (StubCandidate candidate in candidates)
            {
                candidateIds.Add(candidate.Id);
            }

            var interview = new InterviewService(new StubAnswerSource());
            interview.StartRound(StubInterviewData.VacancyId, candidateIds);

            _interviewScreen.Initialize(interview, _questionTypes, candidates);

            // Роутер запомнит выбор и покажет экран, когда PanelRenderer загрузит разметку.
            _router.Show<InterviewScreen>();
        }
    }
}