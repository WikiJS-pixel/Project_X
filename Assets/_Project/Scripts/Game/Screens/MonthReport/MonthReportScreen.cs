using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Отчёт месяца: план и факт, деньги, метрики, реплика босса. Цепочки причин добавим с F5.
    /// Отчёт передаёт GameFlow через SetReport до показа.
    /// </summary>
    public sealed class MonthReportScreen : ScreenBase
    {
        private const string TitleLabelName = "TitleLabel";
        private const string BossNameLabelName = "BossNameLabel";
        private const string BossLineLabelName = "BossLineLabel";

        private const string PlanTitleLabelName = "PlanTitleLabel";
        private const string PlanColumnLabelName = "PlanColumnLabel";
        private const string FactColumnLabelName = "FactColumnLabel";
        private const string SalesCaptionName = "SalesCaptionLabel";
        private const string SalesPlanName = "SalesPlanLabel";
        private const string SalesFactName = "SalesFactLabel";
        private const string SalesStatusName = "SalesStatusLabel";
        private const string ShipmentCaptionName = "ShipmentCaptionLabel";
        private const string ShipmentPlanName = "ShipmentPlanLabel";
        private const string ShipmentFactName = "ShipmentFactLabel";
        private const string ShipmentStatusName = "ShipmentStatusLabel";
        private const string DeliveredCaptionName = "DeliveredCaptionLabel";
        private const string DeliveredValueName = "DeliveredValueLabel";

        private const string MoneyTitleLabelName = "MoneyTitleLabel";
        private const string CashBeforeCaptionName = "CashBeforeCaptionLabel";
        private const string CashBeforeValueName = "CashBeforeValueLabel";
        private const string RevenueCaptionName = "RevenueCaptionLabel";
        private const string RevenueValueName = "RevenueValueLabel";
        private const string SalariesCaptionName = "SalariesCaptionLabel";
        private const string SalariesValueName = "SalariesValueLabel";
        private const string RentCaptionName = "RentCaptionLabel";
        private const string RentValueName = "RentValueLabel";
        private const string NetCaptionName = "NetCaptionLabel";
        private const string NetValueName = "NetValueLabel";
        private const string CashAfterCaptionName = "CashAfterCaptionLabel";
        private const string CashAfterValueName = "CashAfterValueLabel";

        private const string MetricsTitleLabelName = "MetricsTitleLabel";
        private const string MoraleCaptionName = "MoraleCaptionLabel";
        private const string MoraleValueName = "MoraleValueLabel";
        private const string ReputationCaptionName = "ReputationCaptionLabel";
        private const string ReputationValueName = "ReputationValueLabel";
        private const string BossTrustCaptionName = "BossTrustCaptionLabel";
        private const string BossTrustValueName = "BossTrustValueLabel";

        private const string ContinueButtonName = "ContinueButton";

        private const string TitleKey = "ui.report.title";
        private const string BossNameKey = "ui.boss.name";
        private const string BossSuccessKey = "ui.report.boss_success";
        private const string BossPlanMissedKey = "ui.report.boss_plan_missed";
        private const string BossCashInMinusKey = "ui.report.boss_cash_in_minus";
        private const string BossDefeatCashKey = "ui.report.boss_defeat_cash";
        private const string BossDefeatTrustKey = "ui.report.boss_defeat_trust";
        private const string PlanTitleKey = "ui.report.plan_title";
        private const string PlanColumnKey = "ui.report.plan_column";
        private const string FactColumnKey = "ui.report.fact_column";
        private const string SalesKey = "ui.report.sales";
        private const string ShipmentKey = "ui.report.shipment";
        private const string DeliveredKey = "ui.report.delivered";
        private const string PlanDoneKey = "ui.report.plan_done";
        private const string PlanFailedKey = "ui.report.plan_failed";
        private const string MoneyTitleKey = "ui.report.money_title";
        private const string CashBeforeKey = "ui.report.cash_before";
        private const string RevenueKey = "ui.report.revenue";
        private const string SalariesKey = "ui.report.salaries";
        private const string RentKey = "ui.report.rent";
        private const string NetKey = "ui.report.net";
        private const string CashAfterKey = "ui.report.cash_after";
        private const string MetricsTitleKey = "ui.report.metrics_title";
        private const string MoraleKey = "ui.report.morale";
        private const string ReputationKey = "ui.report.reputation";
        private const string BossTrustKey = "ui.report.boss_trust";
        private const string ContinueKey = "ui.report.continue";
        private const string FinishKey = "ui.report.finish";

        private const string MonthArgument = "month";
        private const string GoodClass = "info-card__value--good";
        private const string BadClass = "info-card__value--bad";

        private readonly List<VisualElement> _boundTexts = new List<VisualElement>();

        private MonthReport? _report;
        private Button _continueButton;

        /// <summary>Игрок прочитал отчёт.</summary>
        public event Action ContinueClicked;

        public void SetReport(MonthReport report)
        {
            _report = report;
        }

        protected override void OnBind()
        {
            _continueButton = Require<Button>(ContinueButtonName);
        }

        protected override void OnShown()
        {
            if (!_report.HasValue)
            {
                throw new InvalidOperationException("MonthReportScreen показан до SetReport: отчёт передаёт GameFlow.");
            }

            MonthReport report = _report.Value;

            var monthArguments = new Dictionary<string, object> { { MonthArgument, report.Month } };
            BindText(TitleLabelName, TitleKey, monthArguments);
            BindText(BossNameLabelName, BossNameKey);
            BindText(BossLineLabelName, GetBossLineKey(report));

            ShowPlans(report);
            ShowMoney(report);
            ShowMetrics(report);

            Bind(_continueButton, report.Verdict == MonthVerdict.Defeat ? FinishKey : ContinueKey);
            _continueButton.clicked += OnContinueClicked;
        }

        protected override void OnHidden()
        {
            // При выгрузке сцены дерево уже разобрано (panel == null): трогать элементы нельзя.
            if (_continueButton != null && _continueButton.panel != null)
            {
                _continueButton.clicked -= OnContinueClicked;

                foreach (VisualElement element in _boundTexts)
                {
                    UiText.Unbind(element);
                }
            }

            _boundTexts.Clear();
        }

        private static string GetBossLineKey(MonthReport report)
        {
            switch (report.Verdict)
            {
                case MonthVerdict.Success:
                    return BossSuccessKey;
                case MonthVerdict.PlanMissed:
                    return BossPlanMissedKey;
                case MonthVerdict.CashInMinus:
                    return BossCashInMinusKey;
                case MonthVerdict.Defeat:
                    return report.Defeat == DefeatReason.BossTrustLost ? BossDefeatTrustKey : BossDefeatCashKey;
                default:
                    throw new InvalidOperationException($"Нет реплики босса для итога {report.Verdict}.");
            }
        }

        private void ShowPlans(MonthReport report)
        {
            MonthSettlement settlement = report.Settlement;

            BindText(PlanTitleLabelName, PlanTitleKey);
            BindText(PlanColumnLabelName, PlanColumnKey);
            BindText(FactColumnLabelName, FactColumnKey);

            BindText(SalesCaptionName, SalesKey);
            SetValue(SalesPlanName, UiNumbers.Format(report.SalesPlan));
            SetValue(SalesFactName, UiNumbers.Format(settlement.SoldOrders));
            ShowPlanStatus(SalesStatusName, report.SalesPlanDone);

            BindText(ShipmentCaptionName, ShipmentKey);
            SetValue(ShipmentPlanName, UiNumbers.Format(report.ShipmentPlan));
            SetValue(ShipmentFactName, UiNumbers.Format(settlement.ShippedOrders));
            ShowPlanStatus(ShipmentStatusName, report.ShipmentPlanDone);

            BindText(DeliveredCaptionName, DeliveredKey);
            SetValue(DeliveredValueName, UiNumbers.Format(settlement.DeliveredOrders));
        }

        private void ShowMoney(MonthReport report)
        {
            MonthSettlement settlement = report.Settlement;

            BindText(MoneyTitleLabelName, MoneyTitleKey);
            BindText(CashBeforeCaptionName, CashBeforeKey);
            SetValue(CashBeforeValueName, UiNumbers.Format(report.CashBefore));
            BindText(RevenueCaptionName, RevenueKey);
            SetValue(RevenueValueName, UiNumbers.FormatDelta(settlement.Revenue));
            BindText(SalariesCaptionName, SalariesKey);
            SetValue(SalariesValueName, UiNumbers.FormatDelta(-settlement.Salaries));
            BindText(RentCaptionName, RentKey);
            SetValue(RentValueName, UiNumbers.FormatDelta(-settlement.Rent));
            BindText(NetCaptionName, NetKey);
            SetColor(SetValue(NetValueName, UiNumbers.FormatDelta(settlement.Net)), settlement.Net >= 0);
            BindText(CashAfterCaptionName, CashAfterKey);
            SetColor(SetValue(CashAfterValueName, UiNumbers.Format(report.CashAfter)), !report.CashInMinus);
        }

        private void ShowMetrics(MonthReport report)
        {
            BindText(MetricsTitleLabelName, MetricsTitleKey);
            BindText(MoraleCaptionName, MoraleKey);
            SetValue(MoraleValueName, UiNumbers.Format(report.Morale));
            BindText(ReputationCaptionName, ReputationKey);
            SetValue(ReputationValueName, UiNumbers.Format(report.Reputation));
            BindText(BossTrustCaptionName, BossTrustKey);
            SetValue(BossTrustValueName, UiNumbers.Format(report.BossTrust));
        }

        // Цвет только дублирует слово: игрок, который не различает цвета, прочтёт итог текстом.
        private void ShowPlanStatus(string labelName, bool done)
        {
            BindText(labelName, done ? PlanDoneKey : PlanFailedKey);
            SetColor(Require<Label>(labelName), done);
        }

        private Label SetValue(string labelName, string value)
        {
            Label label = Require<Label>(labelName);
            label.text = value;
            return label;
        }

        private static void SetColor(Label label, bool isGood)
        {
            label.EnableInClassList(GoodClass, isGood);
            label.EnableInClassList(BadClass, !isGood);
        }

        private void BindText(string labelName, string key, IReadOnlyDictionary<string, object> arguments = null)
        {
            Bind(Require<Label>(labelName), key, arguments);
        }

        private void Bind(VisualElement element, string key, IReadOnlyDictionary<string, object> arguments = null)
        {
            UiText.Bind(element, UiText.UiTable, key, arguments);
            _boundTexts.Add(element);
        }

        private void OnContinueClicked()
        {
            ContinueClicked?.Invoke();
        }
    }
}
