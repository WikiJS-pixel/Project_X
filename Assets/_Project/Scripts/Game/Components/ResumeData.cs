namespace MonstrInvest.Game
{
    /// <summary>Что показывает карточка резюме. Собирается из Candidate и определений вида и вакансии.</summary>
    public readonly struct ResumeData
    {
        public ResumeData(
            string nameKey,
            string speciesNameKey,
            string vacancyNameKey,
            bool hasPreviousJob,
            int experienceYears,
            string educationKey,
            string lastCompanyKey,
            int expectedSalary)
        {
            NameKey = nameKey;
            SpeciesNameKey = speciesNameKey;
            VacancyNameKey = vacancyNameKey;
            HasPreviousJob = hasPreviousJob;
            ExperienceYears = experienceYears;
            EducationKey = educationKey;
            LastCompanyKey = lastCompanyKey;
            ExpectedSalary = expectedSalary;
        }

        public string NameKey { get; }
        public string SpeciesNameKey { get; }
        public string VacancyNameKey { get; }
        public bool HasPreviousJob { get; }
        public int ExperienceYears { get; }
        public string EducationKey { get; }
        public string LastCompanyKey { get; }
        public int ExpectedSalary { get; }

        /// <summary>В резюме попадает только заявленное, а не реальное значение.</summary>
        public static ResumeData From(Core.Candidate candidate, string speciesNameKey, string vacancyNameKey)
        {
            return new ResumeData(
                candidate.NameKey,
                speciesNameKey,
                vacancyNameKey,
                candidate.HasPreviousJob,
                candidate.ClaimedExperienceYears,
                candidate.ClaimedEducationKey,
                candidate.LastCompanyKey,
                candidate.ExpectedSalary);
        }
    }
}