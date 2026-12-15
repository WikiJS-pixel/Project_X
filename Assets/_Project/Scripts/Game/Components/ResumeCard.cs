using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Компонент «Резюме»: заполняет карточку из ResumeCard.uxml данными кандидата.
    /// Не MonoBehaviour: создаётся экраном по готовой разметке.
    /// </summary>
    public sealed class ResumeCard
    {
        private const string NameLabelName = "NameLabel";
        private const string SpeciesLabelName = "SpeciesLabel";
        private const string VacancyCaptionName = "VacancyCaptionLabel";
        private const string VacancyValueName = "VacancyValueLabel";
        private const string ExperienceCaptionName = "ExperienceCaptionLabel";
        private const string ExperienceValueName = "ExperienceValueLabel";
        private const string EducationCaptionName = "EducationCaptionLabel";
        private const string EducationValueName = "EducationValueLabel";
        private const string LastCompanyCaptionName = "LastCompanyCaptionLabel";
        private const string LastCompanyValueName = "LastCompanyValueLabel";
        private const string SalaryCaptionName = "SalaryCaptionLabel";
        private const string SalaryValueName = "SalaryValueLabel";

        private const string VacancyKey = "ui.resume.vacancy";
        private const string ExperienceKey = "ui.resume.experience";
        private const string EducationKey = "ui.resume.education";
        private const string LastCompanyKey = "ui.resume.last_company";
        private const string SalaryKey = "ui.resume.salary";
        private const string ExperienceValueKey = "ui.resume.experience_value";
        private const string FirstJobKey = "ui.resume.first_job";
        private const string SalaryValueKey = "ui.resume.salary_value";

        private const string YearsArgument = "years";
        private const string SalaryArgument = "salary";
        private const string EmptyValue = "—";

        private readonly Label _nameLabel;
        private readonly Label _speciesLabel;
        private readonly Label _vacancyCaption;
        private readonly Label _vacancyValue;
        private readonly Label _experienceCaption;
        private readonly Label _experienceValue;
        private readonly Label _educationCaption;
        private readonly Label _educationValue;
        private readonly Label _lastCompanyCaption;
        private readonly Label _lastCompanyValue;
        private readonly Label _salaryCaption;
        private readonly Label _salaryValue;

        public ResumeCard(VisualElement root)
        {
            if (root == null)
            {
                throw new ArgumentNullException(nameof(root));
            }

            _nameLabel = Require(root, NameLabelName);
            _speciesLabel = Require(root, SpeciesLabelName);
            _vacancyCaption = Require(root, VacancyCaptionName);
            _vacancyValue = Require(root, VacancyValueName);
            _experienceCaption = Require(root, ExperienceCaptionName);
            _experienceValue = Require(root, ExperienceValueName);
            _educationCaption = Require(root, EducationCaptionName);
            _educationValue = Require(root, EducationValueName);
            _lastCompanyCaption = Require(root, LastCompanyCaptionName);
            _lastCompanyValue = Require(root, LastCompanyValueName);
            _salaryCaption = Require(root, SalaryCaptionName);
            _salaryValue = Require(root, SalaryValueName);

            BindCaptions();
        }

        public void Show(ResumeData data)
        {
            UiText.Bind(_nameLabel, UiText.ContentTable, data.NameKey);
            UiText.Bind(_speciesLabel, UiText.ContentTable, data.SpeciesNameKey);
            UiText.Bind(_vacancyValue, UiText.ContentTable, data.VacancyNameKey);
            UiText.Bind(_educationValue, UiText.ContentTable, data.EducationKey);

            if (data.HasPreviousJob)
            {
                UiText.Bind(
                    _experienceValue, UiText.UiTable, ExperienceValueKey,
                    Arguments(YearsArgument, data.ExperienceYears));
                UiText.Bind(_lastCompanyValue, UiText.ContentTable, data.LastCompanyKey);
            }
            else
            {
                UiText.Bind(_experienceValue, UiText.UiTable, FirstJobKey);
                UiText.Unbind(_lastCompanyValue);
                _lastCompanyValue.text = EmptyValue;
            }

            UiText.Bind(
                _salaryValue, UiText.UiTable, SalaryValueKey,
                Arguments(SalaryArgument, data.ExpectedSalary));
        }

        /// <summary>Снять все привязки. Вызывать, когда экран скрывается.</summary>
        public void Unbind()
        {
            foreach (Label label in AllLabels())
            {
                UiText.Unbind(label);
            }
        }

        private void BindCaptions()
        {
            UiText.Bind(_vacancyCaption, VacancyKey);
            UiText.Bind(_experienceCaption, ExperienceKey);
            UiText.Bind(_educationCaption, EducationKey);
            UiText.Bind(_lastCompanyCaption, LastCompanyKey);
            UiText.Bind(_salaryCaption, SalaryKey);
        }

        private IEnumerable<Label> AllLabels()
        {
            yield return _nameLabel;
            yield return _speciesLabel;
            yield return _vacancyCaption;
            yield return _vacancyValue;
            yield return _experienceCaption;
            yield return _experienceValue;
            yield return _educationCaption;
            yield return _educationValue;
            yield return _lastCompanyCaption;
            yield return _lastCompanyValue;
            yield return _salaryCaption;
            yield return _salaryValue;
        }

        private static Dictionary<string, object> Arguments(string name, object value)
        {
            return new Dictionary<string, object> { [name] = value };
        }

        private static Label Require(VisualElement root, string elementName)
        {
            Label label = root.Q<Label>(elementName);

            if (label == null)
            {
                throw new InvalidOperationException($"В разметке ResumeCard нет Label с именем {elementName}.");
            }

            return label;
        }
    }
}