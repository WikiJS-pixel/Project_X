using System;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// Баланс игры в одном ассете (Data/Balance/BalanceConfig.asset). Поля — по Docs/data-model.md, раздел 4.8.
    /// Пока здесь только числа F4. Остальные поля переносим по мере перехода сервисов на конфиг (Р-23).
    [CreateAssetMenu(fileName = "BalanceConfig", menuName = "MonstrInvest/Balance Config", order = 10)]
    public sealed class BalanceConfig : ScriptableObject
    {
        private const int OfferTierCount = 3;
        private const int RejectionKindCount = 3;

        [Tooltip("Множитель зарплаты по ступеням оффера, в порядке: ниже минимума, около минимума, выше ожиданий. Первые две ступени считаются от MinSalary, третья от ExpectedSalary.")]
        [SerializeField] private float[] _offerTierSalaryMultipliers = { 0.85f, 1f, 1.1f };

        [Tooltip("Изменение репутации за отказ, в порядке: шаблон, молчание, обратная связь.")]
        [SerializeField] private int[] _rejectionReputationDelta = { 0, -5, 3 };

        public float GetOfferTierSalaryMultiplier(OfferTier tier)
        {
            CheckLength(_offerTierSalaryMultipliers, OfferTierCount, nameof(_offerTierSalaryMultipliers));
            return _offerTierSalaryMultipliers[(int)tier];
        }

        public int GetRejectionReputationDelta(RejectionKind kind)
        {
            CheckLength(_rejectionReputationDelta, RejectionKindCount, nameof(_rejectionReputationDelta));
            return _rejectionReputationDelta[(int)kind];
        }

        private static void CheckLength(Array array, int expected, string fieldName)
        {
            if (array == null || array.Length != expected)
            {
                throw new InvalidOperationException($"В BalanceConfig поле {fieldName} должно содержать {expected} значения.");
            }
        }

        internal void SetUpForTests(float[] offerTierSalaryMultipliers, int[] rejectionReputationDelta)
        {
            _offerTierSalaryMultipliers = offerTierSalaryMultipliers;
            _rejectionReputationDelta = rejectionReputationDelta;
        }

#if UNITY_EDITOR
        // Ловит ошибки заполнения сразу при правке в Inspector.
        private void OnValidate()
        {
            if (_offerTierSalaryMultipliers == null || _offerTierSalaryMultipliers.Length != OfferTierCount)
            {
                Array.Resize(ref _offerTierSalaryMultipliers, OfferTierCount);
            }

            if (_rejectionReputationDelta == null || _rejectionReputationDelta.Length != RejectionKindCount)
            {
                Array.Resize(ref _rejectionReputationDelta, RejectionKindCount);
            }

            for (int i = 0; i < _offerTierSalaryMultipliers.Length; i++)
            {
                if (_offerTierSalaryMultipliers[i] < 0f)
                {
                    _offerTierSalaryMultipliers[i] = 0f;
                }
            }
        }
#endif
    }
}
