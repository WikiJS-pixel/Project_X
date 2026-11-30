using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class SettingsServiceTests
    {
        private const string UnsupportedLanguage = "de";
        private const float OutOfRangeVolume = 5f;

        // Заглушка вместо файла: хранит копию последнего сохранения и считает вызовы.
        private sealed class FakeStorage : ISettingsStorage
        {
            public GameSettings Stored;
            public int SaveCount;

            public bool TryLoad(out GameSettings settings)
            {
                settings = Stored;
                return Stored != null;
            }

            public void Save(GameSettings settings)
            {
                Stored = new GameSettings
                {
                    Version = settings.Version,
                    Language = settings.Language,
                    MasterVolume = settings.MasterVolume,
                    Fullscreen = settings.Fullscreen,
                };
                SaveCount++;
            }
        }

        [Test]
        public void Constructor_WhenNothingSaved_UsesSupportedSystemLanguage()
        {
            var service = new SettingsService(new FakeStorage(), SettingsService.LanguageRu);

            Assert.AreEqual(SettingsService.LanguageRu, service.Language);
        }

        [Test]
        public void Constructor_WhenSystemLanguageUnsupported_UsesFallbackLanguage()
        {
            var service = new SettingsService(new FakeStorage(), UnsupportedLanguage);

            Assert.AreEqual(SettingsService.FallbackLanguage, service.Language);
        }

        [Test]
        public void Constructor_WhenNothingSaved_UsesDefaultVolumeAndScreenMode()
        {
            var service = new SettingsService(new FakeStorage(), SettingsService.LanguageEn);

            Assert.AreEqual(SettingsService.DefaultVolume, service.MasterVolume);
            Assert.AreEqual(SettingsService.DefaultFullscreen, service.Fullscreen);
        }

        [Test]
        public void Constructor_WhenSavedSettingsExist_UsesSavedValues()
        {
            var storage = new FakeStorage
            {
                Stored = new GameSettings
                {
                    Version = SettingsService.CurrentVersion,
                    Language = SettingsService.LanguageEn,
                    MasterVolume = SettingsService.MinVolume,
                    Fullscreen = !SettingsService.DefaultFullscreen,
                },
            };

            var service = new SettingsService(storage, SettingsService.LanguageRu);

            Assert.AreEqual(SettingsService.LanguageEn, service.Language);
            Assert.AreEqual(SettingsService.MinVolume, service.MasterVolume);
            Assert.AreEqual(!SettingsService.DefaultFullscreen, service.Fullscreen);
        }

        [Test]
        public void Constructor_WhenSavedLanguageUnsupported_UsesSystemLanguage()
        {
            var storage = new FakeStorage
            {
                Stored = new GameSettings { Language = UnsupportedLanguage, MasterVolume = SettingsService.DefaultVolume },
            };

            var service = new SettingsService(storage, SettingsService.LanguageRu);

            Assert.AreEqual(SettingsService.LanguageRu, service.Language);
        }

        [Test]
        public void Constructor_WhenSavedVolumeOutOfRange_ClampsVolume()
        {
            var storage = new FakeStorage
            {
                Stored = new GameSettings { Language = SettingsService.LanguageRu, MasterVolume = OutOfRangeVolume },
            };

            var service = new SettingsService(storage, SettingsService.LanguageRu);

            Assert.AreEqual(SettingsService.MaxVolume, service.MasterVolume);
        }

        [Test]
        public void Constructor_WhenSavedVolumeIsNaN_UsesDefaultVolume()
        {
            var storage = new FakeStorage
            {
                Stored = new GameSettings { Language = SettingsService.LanguageRu, MasterVolume = float.NaN },
            };

            var service = new SettingsService(storage, SettingsService.LanguageRu);

            Assert.AreEqual(SettingsService.DefaultVolume, service.MasterVolume);
        }

        [Test]
        public void SetLanguage_WhenUnsupported_Throws()
        {
            var service = new SettingsService(new FakeStorage(), SettingsService.LanguageRu);

            Assert.Throws<ArgumentException>(() => service.SetLanguage(UnsupportedLanguage));
        }

        [Test]
        public void SetLanguage_WhenChanged_SavesAndRaisesEvent()
        {
            var storage = new FakeStorage();
            var service = new SettingsService(storage, SettingsService.LanguageRu);
            int raised = 0;
            service.SettingsChanged += () => raised++;

            service.SetLanguage(SettingsService.LanguageEn);

            Assert.AreEqual(SettingsService.LanguageEn, service.Language);
            Assert.AreEqual(SettingsService.LanguageEn, storage.Stored.Language);
            Assert.AreEqual(1, storage.SaveCount);
            Assert.AreEqual(1, raised);
        }

        [Test]
        public void SetLanguage_WhenSameValue_DoesNotSaveOrRaiseEvent()
        {
            var storage = new FakeStorage();
            var service = new SettingsService(storage, SettingsService.LanguageRu);
            int raised = 0;
            service.SettingsChanged += () => raised++;

            service.SetLanguage(SettingsService.LanguageRu);

            Assert.AreEqual(0, storage.SaveCount);
            Assert.AreEqual(0, raised);
        }

        [Test]
        public void SetMasterVolume_WhenAboveMax_ClampsToMax()
        {
            var storage = new FakeStorage();
            var service = new SettingsService(storage, SettingsService.LanguageRu);

            service.SetMasterVolume(OutOfRangeVolume);

            Assert.AreEqual(SettingsService.MaxVolume, service.MasterVolume);
            Assert.AreEqual(SettingsService.MaxVolume, storage.Stored.MasterVolume);
        }

        [Test]
        public void SetFullscreen_WhenChanged_SavesAndRaisesEvent()
        {
            var storage = new FakeStorage();
            var service = new SettingsService(storage, SettingsService.LanguageRu);
            int raised = 0;
            service.SettingsChanged += () => raised++;

            service.SetFullscreen(!SettingsService.DefaultFullscreen);

            Assert.AreEqual(!SettingsService.DefaultFullscreen, storage.Stored.Fullscreen);
            Assert.AreEqual(1, raised);
        }
    }
}
