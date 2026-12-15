using System;
using System.Collections.Generic;
using UnityEngine;

namespace MonstrInvest.Core
{
    /// Кандидат на вакансию: видимая часть (резюме) и скрытая. Поля — по Docs/data-model.md, раздел 5.
    /// Ссылается на определения через Id, не через ассеты.
    [Serializable]
    public sealed class Candidate
    {
        [SerializeField] private string _id;
        [SerializeField] private string _speciesId;
        [SerializeField] private string _nameKey;
        [SerializeField] private string _vacancyId;
        [SerializeField] private List<string> _traitIds = new List<string>();
        [SerializeField] private Motivation _motivation;
        [SerializeField] private int _expectedSalary;
        [SerializeField] private int _minSalary;
        [SerializeField] private float _productivity;
        [SerializeField] private List<ResumeField> _embellishedFields = new List<ResumeField>();
        [SerializeField] private bool _hasPreviousJob;
        [SerializeField] private bool _isStar;

        // Резюме: то, что видит игрок.
        [SerializeField] private int _claimedExperienceYears;
        [SerializeField] private string _claimedEducationKey;
        [SerializeField] private string _lastCompanyKey;

        // Правда: скрыта от игрока.
        [SerializeField] private int _realExperienceYears;
        [SerializeField] private string _realEducationKey;

        public Candidate(
            string id,
            string speciesId,
            string nameKey,
            string vacancyId,
            IEnumerable<string> traitIds,
            Motivation motivation,
            int expectedSalary,
            int minSalary,
            float productivity,
            IEnumerable<ResumeField> embellishedFields,
            bool hasPreviousJob,
            int claimedExperienceYears,
            string claimedEducationKey,
            string lastCompanyKey,
            int realExperienceYears,
            string realEducationKey,
            bool isStar = false)
        {
            _id = id;
            _speciesId = speciesId;
            _nameKey = nameKey;
            _vacancyId = vacancyId;
            _traitIds = new List<string>(traitIds ?? Array.Empty<string>());
            _motivation = motivation;
            _expectedSalary = expectedSalary;
            _minSalary = minSalary;
            _productivity = productivity;
            _embellishedFields = new List<ResumeField>(embellishedFields ?? Array.Empty<ResumeField>());
            _hasPreviousJob = hasPreviousJob;
            _claimedExperienceYears = claimedExperienceYears;
            _claimedEducationKey = claimedEducationKey;
            _lastCompanyKey = lastCompanyKey;
            _realExperienceYears = realExperienceYears;
            _realEducationKey = realEducationKey;
            _isStar = isStar;
        }

        public string Id => _id;
        public string SpeciesId => _speciesId;
        public string NameKey => _nameKey;
        public string VacancyId => _vacancyId;
        public IReadOnlyList<string> TraitIds => _traitIds;
        public Motivation Motivation => _motivation;
        public int ExpectedSalary => _expectedSalary;
        public int MinSalary => _minSalary;
        public float Productivity => _productivity;
        public IReadOnlyList<ResumeField> EmbellishedFields => _embellishedFields;
        public bool HasPreviousJob => _hasPreviousJob;
        public bool IsStar => _isStar;

        public int ClaimedExperienceYears => _claimedExperienceYears;
        public string ClaimedEducationKey => _claimedEducationKey;
        public string LastCompanyKey => _lastCompanyKey;
        public int RealExperienceYears => _realExperienceYears;
        public string RealEducationKey => _realEducationKey;

        /// Кандидат приукрасил хотя бы один пункт резюме. Пока одно значение на всего кандидата.
        public bool IsLying => _embellishedFields.Count > 0;

        public bool IsEmbellished(ResumeField field)
        {
            return _embellishedFields.Contains(field);
        }
    }
}