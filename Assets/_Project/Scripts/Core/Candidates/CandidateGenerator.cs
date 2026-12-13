using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// Собирает кандидатов раунда из вида, черт, мотивации и имени (GDD, раздел 6).
    /// Один seed + одна вакансия + один номер раунда = одни и те же кандидаты.
    public sealed class CandidateGenerator
    {
        public const string EducationNone = "education.none.name";
        public const string EducationCourses = "education.courses.name";
        public const string EducationCollege = "education.college.name";
        public const string EducationUniversity = "education.university.name";

        public static readonly IReadOnlyList<string> EducationKeys = new[]
        {
            EducationNone, EducationCourses, EducationCollege, EducationUniversity,
        };

        public static readonly IReadOnlyList<string> CompanyKeys = new[]
        {
            "company.01.name", "company.02.name", "company.03.name",
            "company.04.name", "company.05.name", "company.06.name",
        };

        private const string IdPrefix = "cand_";
        private const string IdFormat = "D4";
        private const int MaxRealExperienceYears = 8;
        private const int EmbellishedYearsMin = 2;
        private const int EmbellishedYearsMax = 4;
        private const int MaxTraitsPerCandidate = 2;
        private const int ExpectedPercentMin = 110;
        private const int ExpectedPercentMax = 130;
        private const int EmbellishedPercentMin = 135;
        private const int EmbellishedPercentMax = 160;
        private const int PercentBase = 100;
        private const float ProductivityMin = 0.9f;
        private const float ProductivityMax = 1.1f;
        private const int ProductivityDigits = 2;

        private static readonly Motivation[] Motivations =
        {
            Motivation.Money, Motivation.Stability, Motivation.Career, Motivation.JustNeedJob,
        };

        private static readonly ResumeField[] EmbellishableFields =
        {
            ResumeField.Experience, ResumeField.Education, ResumeField.PreviousJobs, ResumeField.Salary,
        };

        private readonly int _seed;
        private readonly IReadOnlyList<SpeciesDefinition> _species;
        private readonly CandidateGenerationParameters _parameters;
        private int _issuedCount;

        public CandidateGenerator(
            int seed,
            IReadOnlyList<SpeciesDefinition> species,
            CandidateGenerationParameters parameters = null)
        {
            if (species == null || species.Count == 0)
            {
                throw new ArgumentException("Нужен хотя бы один вид монстра.", nameof(species));
            }

            foreach (SpeciesDefinition definition in species)
            {
                if (definition == null || definition.FirstNameKeys.Count == 0)
                {
                    throw new ArgumentException("У каждого вида должно быть хотя бы одно имя (ошибка контента).", nameof(species));
                }
            }

            _seed = seed;
            _species = species;
            _parameters = parameters ?? new CandidateGenerationParameters();
        }

        /// Кандидаты на вакансию для одного раунда найма.
        public IReadOnlyList<Candidate> Generate(VacancyDefinition vacancy, int roundNumber)
        {
            if (vacancy == null)
            {
                throw new ArgumentNullException(nameof(vacancy));
            }

            var random = new SeededRandom(StableHash.Combine(_seed, vacancy.Id, roundNumber.ToString()));
            int count = random.Range(_parameters.CandidatesMin, _parameters.CandidatesMax + 1);

            var result = new List<Candidate>(count);
            var usedSpecies = new List<SpeciesDefinition>();
            var usedNames = new List<string>();

            for (int i = 0; i < count; i++)
            {
                SpeciesDefinition species = PickSpecies(random, usedSpecies);
                usedSpecies.Add(species);
                string nameKey = PickName(random, species, usedNames);
                usedNames.Add(nameKey);
                result.Add(Build(random, vacancy, species, nameKey));
            }

            return result;
        }

        private Candidate Build(SeededRandom random, VacancyDefinition vacancy, SpeciesDefinition species, string nameKey)
        {
            List<string> traitIds = PickTraits(random, species);
            Motivation motivation = random.Pick(Motivations);

            bool hasJob = !random.Chance(_parameters.NoPreviousJobChance);
            int realYears = hasJob ? random.Range(1, MaxRealExperienceYears + 1) : 0;
            int realEducation = random.Range(0, EducationKeys.Count);
            string companyKey = hasJob ? random.Pick(CompanyKeys) : null;
            int minSalary = random.Range(vacancy.SalaryMin, vacancy.SalaryMax + 1);

            List<ResumeField> embellished = PickEmbellished(random, hasJob, realEducation);

            int claimedYears = embellished.Contains(ResumeField.Experience)
                ? realYears + random.Range(EmbellishedYearsMin, EmbellishedYearsMax + 1)
                : realYears;
            int claimedEducation = embellished.Contains(ResumeField.Education) ? realEducation + 1 : realEducation;

            bool salaryEmbellished = embellished.Contains(ResumeField.Salary);
            int percent = salaryEmbellished
                ? random.Range(EmbellishedPercentMin, EmbellishedPercentMax + 1)
                : random.Range(ExpectedPercentMin, ExpectedPercentMax + 1);
            int expectedSalary = minSalary * percent / PercentBase;

            float productivity = (float)Math.Round(
                ProductivityMin + random.NextFloat() * (ProductivityMax - ProductivityMin),
                ProductivityDigits);

            _issuedCount++;
            string id = IdPrefix + _issuedCount.ToString(IdFormat);

            return new Candidate(
                id, species.Id, nameKey, vacancy.Id, traitIds, motivation,
                expectedSalary, minSalary, productivity, embellished, hasJob,
                claimedYears, EducationKeys[claimedEducation], companyKey,
                realYears, EducationKeys[realEducation]);
        }

        private List<ResumeField> PickEmbellished(SeededRandom random, bool hasJob, int realEducation)
        {
            var result = new List<ResumeField>();

            foreach (ResumeField field in EmbellishableFields)
            {
                bool possible = field switch
                {
                    ResumeField.Experience => hasJob,
                    ResumeField.PreviousJobs => hasJob,
                    ResumeField.Education => realEducation < EducationKeys.Count - 1,
                    _ => true,
                };

                if (possible && result.Count < _parameters.MaxEmbellishedFields && random.Chance(_parameters.EmbellishChance))
                {
                    result.Add(field);
                }
            }

            return result;
        }

        private SpeciesDefinition PickSpecies(SeededRandom random, List<SpeciesDefinition> used)
        {
            var fresh = new List<SpeciesDefinition>();
            foreach (SpeciesDefinition candidate in _species)
            {
                if (!used.Contains(candidate))
                {
                    fresh.Add(candidate);
                }
            }

            return random.Pick(fresh.Count > 0 ? fresh : (IReadOnlyList<SpeciesDefinition>)_species);
        }

        private static string PickName(SeededRandom random, SpeciesDefinition species, List<string> used)
        {
            var fresh = new List<string>();
            foreach (string key in species.FirstNameKeys)
            {
                if (!used.Contains(key))
                {
                    fresh.Add(key);
                }
            }

            return random.Pick(fresh.Count > 0 ? fresh : species.FirstNameKeys);
        }

        private static List<string> PickTraits(SeededRandom random, SpeciesDefinition species)
        {
            var chosen = new List<string>();
            int wanted = random.Range(1, MaxTraitsPerCandidate + 1);

            for (int i = 0; i < wanted; i++)
            {
                int total = 0;
                foreach (WeightedTrait entry in species.TypicalTraits)
                {
                    if (IsPickable(entry, chosen))
                    {
                        total += entry.Weight;
                    }
                }

                if (total == 0)
                {
                    break;
                }

                int roll = random.Range(0, total);
                foreach (WeightedTrait entry in species.TypicalTraits)
                {
                    if (!IsPickable(entry, chosen))
                    {
                        continue;
                    }

                    roll -= entry.Weight;
                    if (roll < 0)
                    {
                        chosen.Add(entry.Trait.Id);
                        break;
                    }
                }
            }

            return chosen;
        }

        private static bool IsPickable(WeightedTrait entry, List<string> chosen)
        {
            return entry.Trait != null && entry.Weight > 0 && !chosen.Contains(entry.Trait.Id);
        }
    }
}