using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Планёрка в начале месяца: реплика босса, планы, бюджет, открытые вакансии.
    /// Данные передаёт GameFlow через SetData до показа.
    /// </summary>
    public sealed class BriefingScreen : ScreenBase
    {
        private const string TitleLabelName = "TitleLabel";
        private const string BossNameLabelName = "BossNameLabel";
        private const string BossLineLabelName = "BossLineLabel";
        private const string GoalsTitleLabelName = "GoalsTitleLabel";
        private const string SalesPlanCaptionName = "SalesPlanCaptionLabel";
        private const string SalesPlanValueName = "SalesPlanValueLabel";
        private const string ShipmentPlanCaptionName = "ShipmentPlanCaptionLabel";
        private const string ShipmentPlanValueName = "ShipmentPlanValueLabel";
        private const string MoneyTitleLabelName = "MoneyTitleLabel";
        private const string BudgetCaptionName = "BudgetCaptionLabel";
        private const string BudgetValueName = "BudgetValueLabel";
        private const string CashCaptionName = "CashCaptionLabel";
        private const string CashValueName = "CashValueLabel";
        private const string VacanciesTitleLabelName = "VacanciesTitleLabel";
        private const string VacancyListName = "VacancyList";
        private const string StartButtonName = "StartButton";

        private const string TitleKey = "ui.briefing.title";
        private const string BossNameKey = "ui.boss.name";
        private const string BossFirstMonthKey = "ui.briefing.boss_first_month";
        private const string BossNextMonthKey = "ui.briefing.boss_next_month";
        private const string GoalsTitleKey = "ui.briefing.goals_title";
        private const string SalesPlanKey = "ui.briefing.sales_plan";
        private const string ShipmentPlanKey = "ui.briefing.shipment_plan";
        private const string MoneyTitleKey = "ui.briefing.money_title";
        private const string BudgetKey = "ui.briefing.budget";
        private const string CashKey = "ui.briefing.cash";
        private const string VacanciesTitleKey = "ui.briefing.vacancies_title";
        private const string SalaryCeilingKey = "ui.briefing.salary_ceiling";
        private const string NoVacanciesKey = "ui.briefing.no_vacancies";
        private const string StartKey = "ui.briefing.start";

        private const string MonthArgument = "month";
        private const string SalaryArgument = "salary";
        private const string VacancyClass = "briefing__vacancy";
        private const string RowClass = "info-card__row";
        private const string CaptionClass = "info-card__caption";
        private const string ValueClass = "info-card__value";

        private readonly List<VisualElement> _boundTexts = new List<VisualElement>();

        private BriefingData _data;

        private Label _salesPlanValue;
        private Label _shipmentPlanValue;
        private Label _budgetValue;
        private Label _cashValue;
        private VisualElement _vacancyList;
        private Button _startButton;

        /// <summary>Игрок готов начать месяц.</summary>
        public event Action StartClicked;

        public void SetData(BriefingData data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
        }

        protected override void OnBind()
        {
            _salesPlanValue = Require<Label>(SalesPlanValueName);
            _shipmentPlanValue = Require<Label>(ShipmentPlanValueName);
            _budgetValue = Require<Label>(BudgetValueName);
            _cashValue = Require<Label>(CashValueName);
            _vacancyList = Require<VisualElement>(VacancyListName);
            _startButton = Require<Button>(StartButtonName);
        }

        protected override void OnShown()
        {
            if (_data == null)
            {
                throw new InvalidOperationException("BriefingScreen показан до SetData: данные месяца передаёт GameFlow.");
            }

            var monthArguments = new Dictionary<string, object> { { MonthArgument, _data.Month } };
            string bossLineKey = _data.Month == GameCalendar.FirstMonth ? BossFirstMonthKey : BossNextMonthKey;

            BindText(Require<Label>(TitleLabelName), TitleKey, monthArguments);
            BindText(Require<Label>(BossNameLabelName), BossNameKey);
            BindText(Require<Label>(BossLineLabelName), bossLineKey);
            BindText(Require<Label>(GoalsTitleLabelName), GoalsTitleKey);
            BindText(Require<Label>(SalesPlanCaptionName), SalesPlanKey);
            BindText(Require<Label>(ShipmentPlanCaptionName), ShipmentPlanKey);
            BindText(Require<Label>(MoneyTitleLabelName), MoneyTitleKey);
            BindText(Require<Label>(BudgetCaptionName), BudgetKey);
            BindText(Require<Label>(CashCaptionName), CashKey);
            BindText(Require<Label>(VacanciesTitleLabelName), VacanciesTitleKey);
            BindText(_startButton, StartKey);

            _salesPlanValue.text = UiNumbers.Format(_data.Goals.SalesPlan);
            _shipmentPlanValue.text = UiNumbers.Format(_data.Goals.ShipmentPlan);
            _budgetValue.text = UiNumbers.FormatDelta(_data.Goals.Budget);
            _cashValue.text = UiNumbers.Format(_data.Cash);

            BuildVacancies();

            _startButton.clicked += OnStartClicked;
        }

        protected override void OnHidden()
        {
            // При выгрузке сцены дерево уже разобрано (panel == null): трогать элементы нельзя.
            if (_startButton != null && _startButton.panel != null)
            {
                _startButton.clicked -= OnStartClicked;

                foreach (VisualElement element in _boundTexts)
                {
                    UiText.Unbind(element);
                }

                _vacancyList.Clear();
            }

            _boundTexts.Clear();
        }

        private void BuildVacancies()
        {
            _vacancyList.Clear();

            if (_data.Vacancies.Count == 0)
            {
                var emptyLabel = new Label();
                emptyLabel.AddToClassList(VacancyClass);
                BindText(emptyLabel, NoVacanciesKey);
                _vacancyList.Add(emptyLabel);
                return;
            }

            foreach (VacancyDefinition vacancy in _data.Vacancies)
            {
                _vacancyList.Add(BuildVacancyRow(vacancy));
            }
        }

        // Название должности и потолок босса: до какой зарплаты он готов платить (Р-29).
        private VisualElement BuildVacancyRow(VacancyDefinition vacancy)
        {
            var row = new VisualElement();
            row.AddToClassList(RowClass);

            var nameLabel = new Label();
            nameLabel.AddToClassList(CaptionClass);
            UiText.Bind(nameLabel, UiText.ContentTable, vacancy.NameKey);
            _boundTexts.Add(nameLabel);

            var ceilingLabel = new Label();
            ceilingLabel.AddToClassList(ValueClass);
            BindText(
                ceilingLabel,
                SalaryCeilingKey,
                new Dictionary<string, object> { { SalaryArgument, UiNumbers.Format(vacancy.SalaryMax) } });

            row.Add(nameLabel);
            row.Add(ceilingLabel);
            return row;
        }

        private void BindText(VisualElement element, string key, IReadOnlyDictionary<string, object> arguments = null)
        {
            UiText.Bind(element, UiText.UiTable, key, arguments);
            _boundTexts.Add(element);
        }

        private void OnStartClicked()
        {
            StartClicked?.Invoke();
        }
    }
}
