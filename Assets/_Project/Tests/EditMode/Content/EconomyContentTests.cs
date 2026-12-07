using MonstrInvest.Core;
using NUnit.Framework;
using UnityEditor;

namespace MonstrInvest.Tests
{
    /// <summary>
    /// Проверяет, что в контенте есть должности, дающие выручку: без продаж и отгрузки её не будет вообще.
    /// </summary>
    public sealed class EconomyContentTests
    {
        private const string VacanciesFolder = "Assets/_Project/Data/Vacancies";

        private static bool AnyVacancyHasRole(EconomyRole role)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:VacancyDefinition", new[] { VacanciesFolder }))
            {
                var vacancy = AssetDatabase.LoadAssetAtPath<VacancyDefinition>(AssetDatabase.GUIDToAssetPath(guid));

                if (vacancy.EconomyRole == role)
                {
                    return true;
                }
            }

            return false;
        }

        [Test]
        public void Vacancies_IncludeSalesRole()
        {
            Assert.IsTrue(AnyVacancyHasRole(EconomyRole.Sales), "Ни у одной должности нет роли Sales: выручка всегда будет нулём");
        }

        [Test]
        public void Vacancies_IncludeShippingRole()
        {
            Assert.IsTrue(AnyVacancyHasRole(EconomyRole.Shipping), "Ни у одной должности нет роли Shipping: выручка всегда будет нулём");
        }
    }
}
