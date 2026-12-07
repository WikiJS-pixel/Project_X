using UnityEngine;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Определение должности (вакансии). Настраивается в Inspector, во время игры только читается.
    /// Поля — по Docs/data-model.md, раздел 4.5.
    /// </summary>
    [CreateAssetMenu(fileName = "vacancy_new", menuName = "MonstrInvest/Vacancy Definition", order = 0)]
    public sealed class VacancyDefinition : ScriptableObject
    {
        private const int MinStage = 1;
        private const int MaxStage = 4;

        [Tooltip("Уникальный Id: vacancy_<имя>. Совпадает с именем ассета. После слияния в main не меняется.")]
        [SerializeField] private string _id;

        [Tooltip("Ключ локализации названия: vacancy.<имя>.name")]
        [SerializeField] private string _nameKey;

        [Tooltip("Офис или склад.")]
        [SerializeField] private WorkZone _zone;

        [Tooltip("На что должность влияет в экономике: продажи, отгрузка или мораль. Без прямого влияния оставь None.")]
        [SerializeField] private EconomyRole _economyRole;

        [Tooltip("С какого этапа компании открывается вакансия.")]
        [Range(MinStage, MaxStage)]
        [SerializeField] private int _stage = MinStage;

        [Tooltip("Базовая продуктивность должности (1 = обычная).")]
        [Min(0f)]
        [SerializeField] private float _baseProductivity = 1f;

        [Tooltip("Рыночная вилка зарплаты, в монетах.")]
        [Min(0)]
        [SerializeField] private int _salaryMin;

        [Min(0)]
        [SerializeField] private int _salaryMax;

        // Наружу — только чтение: менять определения во время игры нельзя.
        public string Id => _id;
        public string NameKey => _nameKey;
        public WorkZone Zone => _zone;
        public EconomyRole EconomyRole => _economyRole;
        public int Stage => _stage;
        public float BaseProductivity => _baseProductivity;
        public int SalaryMin => _salaryMin;
        public int SalaryMax => _salaryMax;

        // internal: видно только внутри Core и в тестах (благодаря AssemblyInfo.cs).
        internal void SetUpForTests(float baseProductivity, EconomyRole economyRole)
        {
            _baseProductivity = baseProductivity;
            _economyRole = economyRole;
        }

#if UNITY_EDITOR
        // Вызывается редактором при каждой правке полей в Inspector: ловит ошибки заполнения сразу.
        private void OnValidate()
        {
            if (_salaryMax < _salaryMin)
            {
                _salaryMax = _salaryMin;
            }

            if (!string.IsNullOrEmpty(_id) && _id != name)
            {
                Debug.LogWarning(
                    $"[{name}] Id '{_id}' не совпадает с именем ассета (data-model.md, раздел 6).", this);
            }
        }
#endif
    }
}