using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MonstrInvest.Core;
using NUnit.Framework;
using UnityEngine;

namespace MonstrInvest.Tests
{
    public sealed class CandidateGeneratorTests
    {
        private const int Seed = 12345;
        private const int Round = 1;
        private const int SalaryMin = 80;
        private const int SalaryMax = 120;
        private const int ManyRuns = 50;

        private readonly List<ScriptableObject> _created = new List<ScriptableObject>();

        private VacancyDefinition _vacancy;
        private List<SpeciesDefinition> _species;

        [SetUp]
        public void SetUp()
        {
            _vacancy = Create<VacancyDefinition>("vacancy_sales");
            SetField(_vacancy, "_salaryMin", SalaryMin);
            SetField(_vacancy, "_salaryMax", SalaryMax);

            TraitDefinition a = Create<TraitDefinition>("trait_a");
            TraitDefinition b = Create<TraitDefinition>("trait_b");
            TraitDefinition c = Create<TraitDefinition>("trait_c");

            SpeciesDefinition zombie = Create<SpeciesDefinition>("species_zombie");
            zombie.SetUpForTests("species_zombie",
                new List<WeightedTrait> { new WeightedTrait(a, 3), new WeightedTrait(b, 1) },
                new List<string> { "name.zombie.01", "name.zombie.02" });

            SpeciesDefinition ghost = Create<SpeciesDefinition>("species_ghost");
            ghost.SetUpForTests("species_ghost",
                new List<WeightedTrait> { new WeightedTrait(c, 2), new WeightedTrait(b, 2) },
                new List<string> { "name.ghost.01", "name.ghost.02" });

            _species = new List<SpeciesDefinition> { zombie, ghost };
        }

        [TearDown]
        public void TearDown()
        {
            foreach (ScriptableObject created in _created)
            {
                UnityEngine.Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        private T Create<T>(string id) where T : ScriptableObject
        {
            T instance = ScriptableObject.CreateInstance<T>();
            SetField(instance, "_id", id);
            _created.Add(instance);
            return instance;
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field, name);
            field.SetValue(target, value);
        }

        private IReadOnlyList<Candidate> Generate(int seed, CandidateGenerationParameters parameters = null)
        {
            return new CandidateGenerator(seed, _species, parameters).Generate(_vacancy, Round);
        }

        [Test]
        public void Generate_SameSeed_ReturnsSameCandidates()
        {
            IReadOnlyList<Candidate> first = Generate(Seed);
            IReadOnlyList<Candidate> second = Generate(Seed);

            Assert.AreEqual(first.Count, second.Count);
            for (int i = 0; i < first.Count; i++)
            {
                Assert.AreEqual(first[i].Id, second[i].Id);
                Assert.AreEqual(first[i].SpeciesId, second[i].SpeciesId);
                Assert.AreEqual(first[i].NameKey, second[i].NameKey);
                Assert.AreEqual(first[i].TraitIds, second[i].TraitIds);
                Assert.AreEqual(first[i].ExpectedSalary, second[i].ExpectedSalary);
                Assert.AreEqual(first[i].EmbellishedFields, second[i].EmbellishedFields);
            }
        }

        [Test]
        public void Generate_CountIsWithinParameters()
        {
            var parameters = new CandidateGenerationParameters(candidatesMin: 3, candidatesMax: 5);

            for (int seed = 0; seed < ManyRuns; seed++)
            {
                int count = Generate(seed, parameters).Count;
                Assert.That(count, Is.InRange(3, 5));
            }
        }

        [Test]
        public void Generate_IdsAreSequentialAcrossRounds()
        {
            var generator = new CandidateGenerator(Seed, _species);

            IReadOnlyList<Candidate> first = generator.Generate(_vacancy, 1);
            IReadOnlyList<Candidate> second = generator.Generate(_vacancy, 2);

            Assert.AreEqual("cand_0001", first[0].Id);
            Assert.AreEqual("cand_" + (first.Count + 1).ToString("D4"), second[0].Id);
        }

        [Test]
        public void Generate_TraitsComeFromSpeciesWithoutDuplicates()
        {
            for (int seed = 0; seed < ManyRuns; seed++)
            {
                foreach (Candidate candidate in Generate(seed))
                {
                    SpeciesDefinition species = _species.Find(s => s.Id == candidate.SpeciesId);
                    Assert.That(candidate.TraitIds.Count, Is.InRange(1, 2));
                    Assert.AreEqual(candidate.TraitIds.Count, new HashSet<string>(candidate.TraitIds).Count);

                    foreach (string traitId in candidate.TraitIds)
                    {
                        Assert.IsTrue(species.TypicalTraits.ToList().Exists(t => t.Trait.Id == traitId));
                    }
                }
            }
        }

        [Test]
        public void Generate_SalaryIsInsideMarketRangeAndExpectedNotBelowMin()
        {
            for (int seed = 0; seed < ManyRuns; seed++)
            {
                foreach (Candidate candidate in Generate(seed))
                {
                    Assert.That(candidate.MinSalary, Is.InRange(SalaryMin, SalaryMax));
                    Assert.GreaterOrEqual(candidate.ExpectedSalary, candidate.MinSalary);
                }
            }
        }

        [Test]
        public void Generate_EmbellishedFieldsNeverExceedLimit()
        {
            var parameters = new CandidateGenerationParameters(embellishChance: 1f, maxEmbellishedFields: 2, noPreviousJobChance: 0f);

            foreach (Candidate candidate in Generate(Seed, parameters))
            {
                Assert.AreEqual(2, candidate.EmbellishedFields.Count);
                Assert.IsTrue(candidate.IsLying);
            }
        }

        [Test]
        public void Generate_WhenEmbellishChanceZero_NobodyLies()
        {
            var parameters = new CandidateGenerationParameters(embellishChance: 0f);

            foreach (Candidate candidate in Generate(Seed, parameters))
            {
                Assert.IsFalse(candidate.IsLying);
                Assert.AreEqual(candidate.RealExperienceYears, candidate.ClaimedExperienceYears);
                Assert.AreEqual(candidate.RealEducationKey, candidate.ClaimedEducationKey);
            }
        }

        [Test]
        public void Generate_WhenFirstJob_HasNoCompanyAndNoExperience()
        {
            var parameters = new CandidateGenerationParameters(embellishChance: 1f, noPreviousJobChance: 1f);

            foreach (Candidate candidate in Generate(Seed, parameters))
            {
                Assert.IsFalse(candidate.HasPreviousJob);
                Assert.IsNull(candidate.LastCompanyKey);
                Assert.AreEqual(0, candidate.ClaimedExperienceYears);
                Assert.IsFalse(candidate.IsEmbellished(ResumeField.Experience));
                Assert.IsFalse(candidate.IsEmbellished(ResumeField.PreviousJobs));
            }
        }

        [Test]
        public void Constructor_WhenNoSpecies_Throws()
        {
            Assert.Throws<ArgumentException>(() => new CandidateGenerator(Seed, new List<SpeciesDefinition>()));
        }

        [Test]
        public void Constructor_WhenSpeciesHasNoNames_Throws()
        {
            SpeciesDefinition empty = Create<SpeciesDefinition>("species_empty");
            empty.SetUpForTests("species_empty", new List<WeightedTrait>(), new List<string>());

            Assert.Throws<ArgumentException>(() => new CandidateGenerator(Seed, new List<SpeciesDefinition> { empty }));
        }
    }
}