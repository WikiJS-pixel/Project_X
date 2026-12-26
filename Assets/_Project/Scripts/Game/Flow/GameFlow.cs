using System;
using System.Collections.Generic;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Ход игры: какой экран показать и что делают его кнопки. Правил игры здесь нет.
    /// Сейчас: планёрка → собеседование → отчёт → планёрка следующего месяца.
    /// Оффер, отказы и события встанут между собеседованием и отчётом (F4, F5).
    /// </summary>
    public sealed class GameFlow : IDisposable
    {
        private readonly ScreenRouter _router;
        private readonly CompanyService _company;
        private readonly MonthCycleService _monthCycle;
        private readonly BriefingScreen _briefingScreen;
        private readonly MonthReportScreen _reportScreen;
        private readonly IReadOnlyList<VacancyDefinition> _vacancies;

        // Пока отчёт на экране, планёрка следующего месяца уже готова, но ждёт кнопки «Дальше».
        private bool _reportOpen;

        public GameFlow(
            ScreenRouter router,
            CompanyService company,
            MonthCycleService monthCycle,
            BriefingScreen briefingScreen,
            MonthReportScreen reportScreen,
            IReadOnlyList<VacancyDefinition> vacancies)
        {
            _router = router;
            _company = company ?? throw new ArgumentNullException(nameof(company));
            _monthCycle = monthCycle ?? throw new ArgumentNullException(nameof(monthCycle));
            _briefingScreen = briefingScreen;
            _reportScreen = reportScreen;
            _vacancies = vacancies ?? throw new ArgumentNullException(nameof(vacancies));
        }

        /// <summary>Игра проиграна, и игрок уже видел отчёт, если он был.</summary>
        public event Action<DefeatReason> GameLost;

        /// <summary>Начинает игру: месячный цикл выдаёт цели, и открывается планёрка.</summary>
        public void Start()
        {
            _monthCycle.MonthPlanned += OnMonthPlanned;
            _monthCycle.MonthReported += OnMonthReported;
            _monthCycle.Defeated += OnDefeated;
            _briefingScreen.StartClicked += OnBriefingStartClicked;
            _reportScreen.ContinueClicked += OnReportContinueClicked;

            _monthCycle.Start();
        }

        public void Dispose()
        {
            _monthCycle.MonthPlanned -= OnMonthPlanned;
            _monthCycle.MonthReported -= OnMonthReported;
            _monthCycle.Defeated -= OnDefeated;
            _briefingScreen.StartClicked -= OnBriefingStartClicked;
            _reportScreen.ContinueClicked -= OnReportContinueClicked;

            _monthCycle.Dispose();
        }

        private void OnMonthPlanned(int month, MonthGoals goals)
        {
            List<VacancyDefinition> open = OpenVacancies.Find(_company.State, _vacancies);
            _briefingScreen.SetData(new BriefingData(month, goals, _company.State.Cash, open));

            if (!_reportOpen)
            {
                _router.Show<BriefingScreen>();
            }
        }

        private void OnMonthReported(MonthReport report)
        {
            _reportOpen = true;
            _reportScreen.SetReport(report);
            _router.Show<MonthReportScreen>();
        }

        // Поражение из отчёта ждёт, пока игрок его прочтёт. Доверие босса может кончиться и посреди недели.
        private void OnDefeated(DefeatReason reason)
        {
            if (!_reportOpen)
            {
                GameLost?.Invoke(reason);
            }
        }

        private void OnBriefingStartClicked()
        {
            _router.Show<InterviewScreen>();
        }

        private void OnReportContinueClicked()
        {
            _reportOpen = false;

            if (_monthCycle.IsDefeated)
            {
                GameLost?.Invoke(_company.State.Defeat);
                return;
            }

            _router.Show<BriefingScreen>();
        }
    }
}
