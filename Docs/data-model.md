# Контракт кода и данных — МонстрИнвест

> **Версия 1.6 · 26.12.2026**
> Этот файл — договор между разработчиками. Код, который ему не соответствует, не проходит ревью.
> Меняется **только через Pull Request**, который одобрили **оба**. При каждом изменении поднимаем версию и пишем строку в `Docs/DECISIONS.md`.

Связанные документы: `Docs/GDD.md` (что делаем), `Docs/DECISIONS.md` (почему так решили).

### Изменения в 1.6
- F3: интервью работает на кандидатах из `CandidateGenerator`; ложь считается по пунктам резюме, которые проверяет вопрос: `CheckedFields` у `QuestionTypeDefinition`, `CandidateSignalContexts` (разделы 4.4, 5, Р-28).
- F3: `UiText` принимает локализуемые подстановки `LocalizedArgument`; строки с `{...}` обязаны быть помечены Smart (разделы 5, 7).
- F6, часть 3: месячный цикл `MonthCycleService`, `MonthReport`, `MonthGoals`, `MonthGoalsSchedule`, `DefeatRules`, контракт штата `IWorker` / `IWorkforce`; новые поля `CompanyState` (раздел 5, Р-39…Р-42).
- F4 + F6: штат хранится в `CompanyState.Employees`, добавляет `CompanyService.AddEmployee` (Р-33); `CompanyWorkforce` передаёт его в месячный цикл; `InterviewService.TrySpendSlots` списывает слоты за обратную связь (Р-34) (раздел 5).
- F6, часть 4: `GameFlow`, экраны `BriefingScreen` (планёрка) и `MonthReportScreen` (отчёт), `OpenVacancies`, `MonthVerdict` (раздел 5, Р-43); общие стили `BossLine.uss`, `InfoCard.uss`; импорт строк из TSV (раздел 7).
- F3: зарплатный вопрос раскрывает мотивацию и минимум: `MotivationAnswer`, `SalaryEstimator`, `SalaryEstimate` (разделы 4.4, 5, Р-44, Р-45). Потолок зарплаты виден на планёрке, реакция кандидата — в блокноте.
- `BalanceConfig`: запланировано поле `MonthGoals` (раздел 4.8, Р-40).

### Изменения в 1.5
- F4, шаг 2: `OfferService` (оффер, найм, отказы), `OfferStatus`, `OfferSettings` в `Core/Offer/`; у `Employee` добавлены `MinLoyalty`/`MaxLoyalty` и проверка недели найма (раздел 5, Р-35…Р-38).
- Список сотрудников и отказов пока хранит `OfferService`; `CompanyState` и `CompanyService` не менялись (Р-33, Р-35).

### Изменения в 1.4
- F1: `Candidate` хранит видимое резюме (`ClaimedExperienceYears`, `ClaimedEducationKey`, `LastCompanyKey`) и скрытую правду (`RealExperienceYears`, `RealEducationKey`); приукрашенные пункты — `EmbellishedFields` (раздел 5).
- F1: `CandidateGenerator` собирает кандидатов раунда из вида, черт, мотивации и имени; один seed + вакансия + номер раунда дают одних и тех же кандидатов, `Id` идут по счётчику через раунды (`cand_0001`, ...) (раздел 5).
- F1: карточка резюме `ResumeCard` (`UI/Components/ResumeCard.uxml` + `.uss`), `ResumeData`, `CandidateInterviewAdapter`; тексты резюме: `Content` (виды, имена, вакансии, образование, компании) и ключи `ui.resume.*` в `UI` (разделы 5, 7).
- F4, шаг 1: типы `OfferTier`, `RejectionKind`, `Offer`, `Rejection`, `Employee` и `OfferCalculator` в `Core/Offer/` (раздел 5, Р-29, Р-30).
- `BalanceConfig` создан в `Core/Balance/`, пока с полями F4: `OfferTierSalaryMultipliers`, `RejectionReputationDelta` (раздел 4.8, Р-31, Р-32).
- Р-22: `Candidate.Productivity` остаётся в модели, формулы его не используют; убрать до релиза среза.

### Изменения в 1.3
- F3: один тип вопроса одному кандидату — только один раз, `AskStatus` (раздел 5, Р-17).
- F3: ответ кандидата зависит только от seed, кандидата и типа вопроса, а не от порядка вопросов (`StableHash`); нет нейтральных ответов — исключение, а не пустой ключ (раздел 5, Р-18).
- Тексты: названия типов вопросов лежат в таблице `UI`, ответы кандидатов (включая нейтральные `answer.neutral.*`) — в `Answers` (раздел 4.4, Р-19).
- F6, часть 1: `GameCalendar`, `CompanyService` (метрики, ход времени, флаги, кулдауны), `CompanyState` хранит флаги и кулдауны списками (разделы 5, Р-20).
- F6, часть 2: `EconomyRole` у должности (раздел 4.5), формулы экономики `Core/Economy/` (раздел 5, Р-21, Р-22).
- `BalanceConfig`: новые поля `MonthsPerStage`, `OrderPrice`, `OrdersPerProductivityPoint` (раздел 4.8, Р-23).
- Модели: в `Core` не используем `HashSet` и `Dictionary` в сериализуемых классах — Unity их не сохраняет (раздел 5).
- Метрики зажимаются через `Math.Clamp`, а не `Mathf.Clamp`: `Core` не использует `UnityEngine` для математики (раздел 5).
- Структура тестов: подпапки по фичам, `Content/` и `Helpers/` (раздел 3).

### Изменения в 1.2
- Уточнено хранение текстов/ключей типов вопросов и ответов в таблицах локализации (`UI` и `Answers`), а не в папке `Content`.
- Зафиксированы типы и сервисы F3: `HonestyFilter`, `AnswerFragment`, `SignalAnswerSource`, `CandidateSignalContext`, `InterviewService`, а также экранный интерфейс `IInterviewCandidate` и расширение `UiText`.

### Изменения в 1.1
- Unity 6.6: вместо устаревшего `UIDocument` — `PanelRenderer`; корневая разметка `UI/GameRoot.uxml` (разделы 3, 9).
- Жизненный цикл экранов: `ScreenBase`, `OnBind` / `OnShown` / `OnHidden` (разделы 8, 9).
- Привязка строк через `UiText.Bind` (раздел 7).
- Динамический Font Asset (раздел 9).
- Настройки приложения: `Core/Settings`, `Game/Settings`, `settings.json` (разделы 3, 5, новый 10.1).
- Язык по умолчанию — решение Р-16 (раздел 7).

---

## 1. Общие правила C#

| Правило | Пример | Почему |
|---|---|---|
| Имена классов, методов, свойств, событий — `PascalCase` | `CandidateGenerator`, `HireCandidate()` | Стандарт C# |
| Приватные поля — `_camelCase` | `private int _slotsLeft;` | Сразу видно, что это поле класса, а не локальная переменная |
| Локальные переменные и параметры — `camelCase` | `int slotCost` | Стандарт C# |
| Константы — `PascalCase` | `private const int MaxCandidates = 5;` | Стандарт C# |
| Интерфейсы начинаются с `I` | `IScreen` | Стандарт C# |
| Один класс — один файл, имя файла = имя класса | `SeededRandom.cs` | Unity требует этого для `MonoBehaviour` и `ScriptableObject`; для остальных — ради порядка |
| Идентификаторы в коде — на английском, комментарии — на русском | | Код читают инструменты, комментарии — мы |
| Поля для Inspector — `[SerializeField] private`, не `public` | `[SerializeField] private int _baseSalary;` | Inspector видит поле, а другой код случайно его не изменит |
| Никаких «магических чисел» | Баланс — в `BalanceConfig`, константы алгоритмов — `const` с именем | Числа меняются в одном месте, и понятно, что они значат |
| Никаких `FindObjectOfType` / `FindFirstObjectByType`, синглтонов и изменяемых `static`-полей | Ссылки — через `[SerializeField]` и `Bootstrap` | В Unity 6.6 включён Fast Enter Play Mode: `static`-поля **не сбрасываются** между запусками Play |
| Случайность — **только** через `SeededRandom` | `UnityEngine.Random` и `System.Random` в `Core` запрещены | Одинаковый seed = одинаковая игра, тесты стабильны |
| Никакого видимого игроку текста в коде и в UXML | Только ключи локализации (раздел 7) | Игра на двух языках с первого дня |
| `Debug.Log` в коммите — только в `Scripts/Game/Debug/` или под `#if UNITY_EDITOR \|\| DEVELOPMENT_BUILD` | | Не засоряем Console и релизную сборку |

---

## 2. Сборки (asmdef) и зависимости

Зависимости идут **только в одну сторону**: `Game → Core`. `Core` ничего не знает про экраны.

| Сборка | Папка | Может ссылаться на | Нельзя |
|---|---|---|---|
| `MonstrInvest.Core` | `Assets/_Project/Scripts/Core/` | `UnityEngine` (только ради `ScriptableObject` и `[Serializable]`) | `UnityEngine.UIElements`, `MonoBehaviour`, `UnityEditor`, `MonstrInvest.Game` |
| `MonstrInvest.Game` | `Assets/_Project/Scripts/Game/` | `MonstrInvest.Core`, UI Toolkit, Localization, Input System | `UnityEditor` |
| `MonstrInvest.Editor` | `Assets/_Project/Scripts/Editor/` | `Core`, `Game`, `UnityEditor` | Попадать в сборку игры (Include Platforms: только Editor) |
| `MonstrInvest.Tests.EditMode` | `Assets/_Project/Tests/EditMode/` | `MonstrInvest.Core` (при необходимости `Game`), NUnit | Попадать в сборку игры |

- Namespace = имя сборки: `MonstrInvest.Core`, `MonstrInvest.Game`, `MonstrInvest.Editor`, `MonstrInvest.Tests`.
- Подпапки **не** добавляют часть к namespace: класс в `Core/Interview/` живёт в `MonstrInvest.Core`. Так не придётся писать длинные `using`.
- Что `Core` не использует `UnityEngine.UIElements` и `MonoBehaviour`, проверяем на ревью.

---

## 3. Структура папок

Внутри каждого слоя папки разложены **по фичам** (F1–F10 из GDD, раздел 17).

```
Docs/                         ← документы (в корне репозитория, рядом с Assets/)
  GDD.md
  data-model.md
  DECISIONS.md
  PLAYTESTS.md
  CREDITS.md
Assets/
  _Project/
    Scripts/
      Core/                   ← MonstrInvest.Core.asmdef
        Common/               SeededRandom, StableHash, общие типы
        Candidates/           F1: определения видов, черт, вакансий; генератор
        Interview/            F3: пул вопросов, подбор ответа, блокнот
        Offer/                F4: оффер, мотивация, найм, отказы
        Events/               F5: события, условия, эффекты, лог причин
        Economy/              F6: продуктивность, выручка, расходы
        Calendar/             F6: недели, месяц, этапы
        Company/              CompanyState и метрики
        Balance/              BalanceConfig
        Settings/             F2: GameSettings, SettingsService, ISettingsStorage
      Game/                   ← MonstrInvest.Game.asmdef
        Bootstrap/            сборщик сцены
        Flow/                 GameFlow — какой экран сейчас
        Screens/<Фича>/       контроллеры экранов (наследники ScreenBase)
        Components/           ScreenBase, ScreenRouter, UiText и контроллеры повторяющихся UI-элементов
        Settings/             F2: хранилище настроек (файл) и их применение (язык, окно)
        Audio/                F9
        Debug/                F7
      Editor/                 ← MonstrInvest.Editor.asmdef (инструменты редактора)
    UI/
      GameRoot.uxml           корневая разметка, её показывает PanelRenderer
      PanelSettings.asset
      Theme/                  тема .tss
      Styles/                 Variables.uss, Common.uss
      Screens/<Фича>/         <Фича>Screen.uxml + .uss
      Components/             ResumeCard.uxml + .uss и т.п.
      Fonts/                  исходный .ttf + динамический Font Asset с кириллицей
    Data/                     ← ассеты ScriptableObject (контент)
      Species/
      Traits/
      Signals/                ответы-«сигналы» черт
      QuestionTypes/
      Vacancies/
      Events/
      Candidates/             ручные «звёздные» кандидаты
      Balance/
    Localization/             таблицы строк и локали
    Scenes/                   MainMenu.unity, Game.unity
    Prefabs/  Art/  Audio/  Settings/
    Tests/EditMode/           ← MonstrInvest.Tests.EditMode.asmdef
      <Фича>/                 тесты по фичам: Settings, Interview, Company, Economy…
      Content/                проверки контента: ассеты и строки локализации
      Helpers/                общие помощники тестов (определения для тестов)
  ThirdParty/                 сторонние ассеты
```

---

## 4. Определения (контент) — `ScriptableObject`

Определения — это то, что мы **настраиваем в редакторе**. Во время игры они **только читаются**.

Общие правила:
- Имя класса заканчивается на `Definition`, ассет лежит в своей папке в `Data/`.
- У каждого определения есть поле `Id` (раздел 6). Сохранения хранят `Id`, а не ссылку на ассет.
- Поля — `[SerializeField] private`, наружу — свойства только для чтения: `public string Id => _id;`.
- Видимые игроку тексты — только ключи локализации (поля с окончанием `Key`).

### 4.1. `SpeciesDefinition` — вид монстра (F1)
| Поле | Тип | Смысл |
|---|---|---|
| `Id` | `string` | `species_vampire` |
| `NameKey` | `string` | `species.vampire.name` |
| `TypicalTraits` | `List<WeightedTrait>` | Какие черты чаще встречаются у вида и с каким весом |
| `FirstNameKeys` | `List<string>` | Ключи имён для генератора |
| `PlaceholderColor` | `Color` | Цвет заглушки портрета, пока нет арта |

`WeightedTrait` — `[Serializable]` класс: `Trait` (`TraitDefinition`), `Weight` (`int`, > 0).

### 4.2. `TraitDefinition` — черта (F1)
| Поле | Тип | Смысл |
|---|---|---|
| `Id` | `string` | `trait_conflict` |
| `NameKey` | `string` | `trait.conflict.name` — видно только в отладке и в отчёте |
| `Polarity` | `TraitPolarity` | `Buff` / `Debuff` |
| `RoleModifiers` | `List<RoleModifier>` | Множитель продуктивности для конкретных вакансий |
| `DefaultModifier` | `float` | Множитель для остальных вакансий (обычно `1`) |
| `TeamMoraleDelta` | `int` | Сколько черта даёт или отнимает у морали команды в неделю |

`RoleModifier` — `[Serializable]`: `Vacancy` (`VacancyDefinition`), `ProductivityMultiplier` (`float`).

### 4.3. `TraitSignalsDefinition` — как черта проявляется в ответах (F3)
Лежит в `Data/Signals/`, **отдельно** от черты, чтобы тексты и баланс правили разные люди без конфликтов.

| Поле | Тип | Смысл |
|---|---|---|
| `Id` | `string` | `signals_conflict` |
| `Trait` | `TraitDefinition` | Чья это черта |
| `Fragments` | `List<AnswerFragment>` | Варианты ответов |

`AnswerFragment` — `[Serializable]`:
| Поле | Тип | Смысл |
|---|---|---|
| `QuestionType` | `QuestionTypeDefinition` | На какой тип вопроса это ответ |
| `Honesty` | `HonestyFilter` | `Any` / `OnlyWhenLying` / `OnlyWhenHonest` |
| `TextKey` | `string` | `answer.conflict.personal.01` |
| `Reaction` | `Reaction` | `Calm` / `Nervous` / `Pleased` — эмоция портрета |
| `Priority` | `int` | Больше — выбирается раньше, если подходит несколько |

### 4.4. `QuestionTypeDefinition` — тип вопроса (F3)
Таблица Content хранит строки видов, черт, вакансий и имён (species.*, trait.*, vacancy.*, name.*).
Названия типов вопросов (`question.*.name`) лежат в таблице `UI`, а ответы кандидатов, включая нейтральные (`answer.neutral.<тип>.<номер>`), — в таблице `Answers`.

| Поле | Тип | Смысл |
|---|---|---|
| `Id` | `string` | `question_skills`, `question_situational`, `question_personal`, `question_salary`, `question_practical`, `question_reference_call` |
| `NameKey` | `string` | `question.skills.name` |
| `SlotCost` | `int` | 1 или 2 |
| `RequiresPreviousJob` | `bool` | `true` у звонка на прошлую работу |
| `NeutralAnswerKeys` | `List<string>` | Ответы, когда ни одна черта не дала своего |
| `CheckedFields` | `List<ResumeField>` | Какие пункты резюме проверяет вопрос. Кандидат лжёт в ответе, если приукрасил хотя бы один из них (Р-28). Пустой список — на этом вопросе ложь не проявляется |
| `MotivationAnswers` | `List<MotivationAnswer>` | Ответы по мотивации: `Motivation`, `Honesty`, `TextKey`, `Reaction`. Если подходящий есть, он важнее ответов по чертам. Заполнен только у `question_salary` (Р-44) |

Раскладка `CheckedFields`: `question_skills` — `Experience`, `Education`; `question_practical` — `Experience`; `question_reference_call` — `PreviousJobs`; `question_salary` — `Salary`; `question_situational` и `question_personal` — пусто. Каждый пункт `ResumeField` должен проверять хотя бы один тип вопроса (есть тест).

### 4.5. `VacancyDefinition` — должность (F1)
| Поле | Тип | Смысл |
|---|---|---|
| `Id` | `string` | `vacancy_sales` |
| `NameKey` | `string` | `vacancy.sales.name` |
| `Zone` | `WorkZone` | `Office` / `Warehouse` |
| `EconomyRole` | `EconomyRole` | `None` / `Sales` / `Shipping` / `Morale`: на что должность влияет в экономике (GDD, раздел 5) |
| `Stage` | `int` | С какого этапа компании открывается (1–4) |
| `BaseProductivity` | `float` | Базовая продуктивность должности |
| `SalaryMin`, `SalaryMax` | `int` | Рыночная вилка (в монетах) |

### 4.6. `EventDefinition` — событие (F5)
| Поле | Тип | Смысл |
|---|---|---|
| `Id` | `string` | `event_zombie_lunch` |
| `TitleKey`, `BodyKey` | `string` | `event.zombie_lunch.title`, `event.zombie_lunch.body` |
| `Priority` | `EventPriority` | `Chain` / `NewHire` / `General` (порядок отбора) |
| `Conditions` | `List<EventCondition>` | Все должны выполниться (только «И») |
| `Effects` | `List<EventEffect>` | Применяются, если у события нет выбора |
| `Choices` | `List<EventChoice>` | 0–3 варианта; если есть — `Effects` не используются |
| `CooldownWeeks` | `int` | Через сколько недель может повториться |
| `OncePerGame` | `bool` | Только один раз за игру |

`EventCondition` — `[Serializable]`, одна структура на все виды условий, чтобы было удобно настраивать в Inspector:
| Поле | Тип | Когда используется |
|---|---|---|
| `Type` | `ConditionType` | `HasEmployeeWithTrait`, `HasEmployeeInVacancy`, `NewHireHasTrait`, `FlagSet`, `FlagNotSet`, `MetricCompare`, `OfferTierWas`, `WeekAtLeast` |
| `Trait` | `TraitDefinition` | для условий с чертой |
| `Vacancy` | `VacancyDefinition` | для условий с должностью |
| `Flag` | `string` | для флагов (`flag_lunch_ignored`) |
| `Metric` | `MetricType` | `Cash`, `Morale`, `Reputation`, `BossTrust` |
| `Comparison` | `Comparison` | `Less`, `LessOrEqual`, `Equal`, `GreaterOrEqual`, `Greater` |
| `Value` | `int` | число для сравнения / номер недели |
| `OfferTier` | `OfferTier` | для `OfferTierWas` |

`EventEffect` — `[Serializable]`: `Type` (`ChangeMetric`, `SetFlag`, `ClearFlag`, `EmployeeQuits`), `Metric`, `Delta` (`int`), `Flag`.
`EventChoice` — `[Serializable]`: `TextKey`, `Effects` (`List<EventEffect>`).

### 4.7. `CandidateDefinition` — ручной «звёздный» кандидат (F1)
Те же поля, что у `Candidate` в разделе 5, но заданы вручную, плюс `AppearsFromWeek` (`int`) и `ForVacancy` (`VacancyDefinition`).

### 4.8. `BalanceConfig` — все числа баланса (один ассет)
Лежит в `Data/Balance/BalanceConfig.asset`. **Перед правкой предупреди второго** — этот файл трогают все.

| Поле | Тип | Стартовое значение |
|---|---|---|
| `QuestionSlotsPerCandidate` | `int` | 2 |
| `CandidatesPerVacancyMin`, `Max` | `int` | 3, 5 |
| `StartCash` | `int` | задаём на прототипе |
| `WeeklyRent` | `int` | задаём на прототипе |
| `StartMorale`, `StartReputation`, `StartBossTrust` | `int` | 50 |
| `MoraleFactorAtZero`, `MoraleFactorAtHundred` | `float` | 0.5, 1.0 |
| `OfferTierSalaryMultipliers` | `float[3]` | 0.85 / 1.0 / 1.1 (порядок `OfferTier`: ниже минимума / около / выше ожиданий; подобрать на прототипе) |
| `RejectionReputationDelta` | `int[3]` | 0 / -5 / 3 (порядок `RejectionKind`: шаблон / молчание / обратная связь; подобрать на прототипе) |
| `DefeatNegativeMonths` | `int` | 2 |
| `WeeksPerMonth` | `int` | 4 |
| `MonthsPerStage` | `int` | 3 (этап компании меняется по календарю) |
| `OrderPrice` | `int` | задаём на прототипе (выручка с одного отгруженного заказа) |
| `OrdersPerProductivityPoint` | `float` | задаём на прототипе (заказов в неделю на единицу продуктивности) |
| `MonthGoals` | `List<MonthGoals>` | задаём на прототипе. Поля записи: `SalesPlan`, `ShipmentPlan`, `Budget` (`int`). Позиция в списке — номер месяца, дальше конца списка повторяется последняя запись. **Поля в ассете ещё нет**, пока цели передаются в `MonthGoalsSchedule` (Р-40) |

> `BalanceConfig` создан (Р-31), пока в нём только поля F4. Остальные числа по-прежнему передаются в сервисы параметрами (`EconomyParameters`, конструктор `GameCalendar`), а `QuestionSlotsPerCandidate` остаётся константой `InterviewService.SlotsPerCandidate`: переносим в конфиг по одному сервису, предупредив владельца. Числа F4 читаются через `GetOfferTierSalaryMultiplier(OfferTier)` и `GetRejectionReputationDelta(RejectionKind)`; если длина массива не равна 3, метод бросает `InvalidOperationException`. Порядок значений в `OfferTier` и `RejectionKind` менять нельзя: по нему индексируются массивы.

---

## 5. Модели игры (runtime) — обычные C#-классы в `Core`

Модели **меняются во время игры** и потом попадут в сохранение. Правила:
- Это **не** `MonoBehaviour` и **не** `ScriptableObject`, а обычные классы с `[Serializable]`.
- На определения ссылаются **через `Id`** (`string`), не через ссылку на ассет. Ассет по `Id` находит `ContentDatabase` (появится в F1).
- В сериализуемых моделях не используем `HashSet` и `Dictionary`: Unity их не сохраняет (`JsonUtility` молча теряет данные). Вместо них — `List` (для словарей список записей).
- Менять состояние может только «владеющий» им сервис из `Core`: `InterviewService` меняет раунд, `OfferService` нанимает. Экраны только читают и вызывают методы.

| Модель | Ключевые поля | Фича |
|---|---|---|
| `Candidate` | `Id`, `SpeciesId`, `NameKey`, `VacancyId`, `TraitIds` (`List<string>`), `Motivation` (`Money`/`Stability`/`Career`/`JustNeedJob`), `ExpectedSalary`, `MinSalary`, `Productivity` (`float`, пока не используется, Р-22), `EmbellishedFields` (`List<ResumeField>`), `HasPreviousJob`, `IsStar`. Резюме (видит игрок): `ClaimedExperienceYears`, `ClaimedEducationKey`, `LastCompanyKey`. Правда (скрыта): `RealExperienceYears`, `RealEducationKey`. Вычисляемое: `IsLying` (есть хотя бы один приукрашенный пункт; подбор ответов его не использует, Р-28) | F1 |
| `ResumeField` (enum) | `Experience`, `Education`, `PreviousJobs`, `Salary` | F1 |
| `InterviewRound` | `VacancyId`, `CandidateIds`, `SlotsTotal`, `SlotsLeft`, `Notes` (`List<NoteEntry>`) | F3 |
| `NoteEntry` | `CandidateId`, `QuestionTypeId`, `TextKey`, `Reaction`, `PlayerMark` (`None`/`Plus`/`Minus`/`Question`) | F3 |
| `Offer` | `CandidateId`, `Tier` (`BelowMin`/`AroundMin`/`AboveExpected`), `Salary` | F4 |
| `Rejection` | `CandidateId`, `Kind` (`Template`/`Silence`/`Feedback`) | F4 |
| `Employee` | `Id`, `CandidateSnapshot` (копия `Candidate`), `Salary`, `OfferTier`, `HiredWeek`, `Loyalty` (0–100) | F4 |
| `CompanyState` | `Week`, `Stage`, `Cash`, `Morale`, `Reputation`, `BossTrust`, `SalesPlan`, `ShipmentPlan`, `MonthSoldOrders`, `MonthShippedOrders` (`float`, накоплено с начала месяца), `NegativeMonthsInRow`, `Defeat` (`DefeatReason`), `Employees` (`List<Employee>`), `Flags` (`List<string>`), `EventCooldowns` (`List<EventCooldown>`). Добавим позже: `CauseLog` (с F5), `RandomState` (с сохранениями) | F6 |
| `EventCooldown` | `EventId`, `WeeksLeft` | F6 |
| `CauseRecord` | `Week`, `EventId`, `Links` (`List<CauseLink>`), `MetricDeltas` | F5 |
| `CauseLink` | `Kind` (`Trait`/`Hire`/`Offer`/`Flag`/`Metric`/`Choice`), `RefId`, `TextKey` | F5 |

### Единицы и диапазоны
- **Деньги** — `int`, в «монетах», без дробей. Никаких `float` для денег. Касса может быть отрицательной (два месячных отчёта подряд в минусе — поражение).
- **Мораль, репутация, доверие босса, лояльность** — `int` от 0 до 100. Каждое изменение проходит через `CompanyService.Change`, который зажимает значение в этом диапазоне (`Math.Clamp`: `Core` не использует `Mathf`). Это правило — для **игровых метрик** (касса — исключение, см. выше). Настройки приложения живут по своим правилам (раздел 10.1): например, громкость — `float` от 0 до 1.
- **Продуктивность и множители** — `float`.
- **Время** — номер недели `Week` (`int`, с 1). Месяц считается: `(Week - 1) / WeeksPerMonth + 1`. Отдельно месяц не храним.

### Сервисы и типы подбора ответов (F3)
- `InterviewService` (`Core/Interview/`) — единственный владелец `InterviewRound`: управляет стартом раунда, проверкой возможности вопроса (`CheckAsk`), списанием слотов (`Ask`), добавлением записей в блокнот и установкой флажков (`SetMark`), рассылая события `RoundStarted`, `QuestionAsked`, `MarkChanged`. `TrySpendSlots(count)` тратит слоты не на вопрос (обратная связь при отказе, Р-34); если их не хватает, возвращает `false` и ничего не меняет. `CheckAsk` и `Ask` возвращают `AskStatus` (`Ok`, `NoRound`, `UnknownCandidate`, `NoPreviousJob`, `AlreadyAsked`, `NotEnoughSlots`). Один тип вопроса одному кандидату можно задать только один раз (Р-17). Слоты — общий пул на раунд: `SlotsPerCandidate` на каждого кандидата.
- `IAnswerSource` и `InterviewAnswer` (`Core/Interview/`) — источник ответа (`TextKey`, `Reaction`) для `InterviewService`.
- `HonestyFilter` (`Any`, `OnlyWhenLying`, `OnlyWhenHonest`), `AnswerFragment` и `CandidateSignalContext` (`Core/Interview/`) — фильтр фрагментов сигнала черты и контекст кандидата при подборе ответа.
- `CandidateSignalContexts` (`Core/Interview/`) — собирает `CandidateSignalContext` из `Candidate` и типа вопроса: `IsLying` = приукрашен хотя бы один пункт из `CheckedFields` (Р-28).
- `SalaryEstimator` (`Core/Interview/`) — что игрок знает о минимуме кандидата: диапазон `SalaryEstimate` по цифре из резюме; после зарплатного вопроса — точная сумма у честного, суженный диапазон у завысившего (Р-45). Проценты совпадают с `CandidateGenerator`, за этим следит тест.
- `SignalAnswerSource` (`Core/Interview/`) — сначала ищет ответ по мотивации (`MotivationAnswers`), затем подбирает подходящий `AnswerFragment` по чертам кандидата, `QuestionTypeDefinition` и `HonestyFilter` с учётом `Priority`; среди равных выбирает отдельный `SeededRandom` на каждый вопрос (seed = `StableHash(seed, кандидат, тип вопроса)`), поэтому ответ не зависит от порядка вопросов, а при отсутствии совпадений откатывается на `NeutralAnswerKeys` с `Reaction.Calm`; если нейтральных ответов нет, бросает исключение (ошибка контента).
- `IInterviewCandidate` (`Game/Screens/Interview/`) — экранный контракт данных кандидата (включая `NameKey`, `HasPreviousJob`, цвет заглушки портрета, данные карточки `Resume` (`ResumeData`) и аргументы подстановок для локализации).
- `InterviewCandidateFactory` (`Game/Screens/Interview/`) — собирает `CandidateInterviewAdapter` из `Candidate`, вида и вакансии.
- `UiText` (`Game/Components/`) — поддерживает привязку к указанной таблице (`UiTable`, `AnswersTable`, `ContentTable`), передачу аргументов подстановки и снятие привязки (`Unbind`) при скрытии экрана. Аргумент `LocalizedArgument(таблица, ключ)` подставляется переводом и обновляется при смене языка, остальные значения — как есть.

### Календарь, компания и экономика (F6)
- `GameCalendar` (`Core/Calendar/`) — по номеру недели считает месяц, неделю в месяце и этап компании. Этап меняется каждые `MonthsPerStage` месяцев по календарю и не превышает 4.
- `CompanyService` (`Core/Company/`) — владелец `CompanyState`: штат (`AddEmployee`; повтор `Id` или кандидата — исключение), метрики (`Get`, `Change`: мораль, репутация и доверие зажимаются в 0–100, касса нет), ход времени (`EndWeek`), флаги (`HasFlag`, `SetFlag`, `ClearFlag`) и кулдауны событий (`GetCooldown`, `SetCooldown`). События: `EmployeeAdded`, `MetricChanged`, `WeekEnded`, `MonthEnded`, `WeekStarted`, `MonthStarted`, `StageChanged`. Порядок в `EndWeek`: `WeekEnded` → `MonthEnded` (если месяц закончился) → обновление состояния → `WeekStarted` → `MonthStarted` → `StageChanged`. С флагами и кулдаунами работаем только через сервис.
- `EconomyRole` (`Core/Economy/`) — на что должность влияет в экономике; задаётся у `VacancyDefinition`.
- `EconomyParameters`, `ProductivityCalculator`, `ProductionCalculator`, `SettlementCalculator`, `TeamMoraleCalculator`, `WorkerOutput`, `WeeklyProduction`, `MonthSettlement` (`Core/Economy/`) — формулы GDD, раздел 10, как чистые функции. Продуктивность: `P = базовая × ∏ множителей черт × K морали × K синергии` (K синергии пока 1). Выпуск считается по неделям: Sales даёт «Продано», Shipping — «Отгружено». Выручка за месяц = `min(Продано, Отгружено) × цена`, дробные заказы округляются вниз. Зарплаты и аренда списываются при расчёте месяца, события меняют кассу сразу. Числа берутся из `EconomyParameters`, позже из `BalanceConfig`.
- `StableHash` (`Core/Common/`) — стабильный хэш строк (FNV-1a) для получения seed из нескольких значений. `string.GetHashCode` для этого не годится.

### Месячный цикл и поражение (F6)
- `MonthCycleService` (`Core/Economy/`) — подписан на события `CompanyService`. `Start()` подписывает сервис и выдаёт цели текущего месяца, `Dispose()` отписывает. События: `MonthPlanned` (данные планёрки), `MonthReported` (данные отчёта), `Defeated`.
  - `WeekEnded`: выпуск недели считается по морали, с которой неделя началась, и копится в `CompanyState`; затем черты штата меняют мораль (Р-39).
  - `MonthEnded`: расчёт, изменение кассы, `MonthReport`, обнуление накопленного, проверка поражения.
  - `MonthStarted`: планы месяца записываются в `CompanyState`, бюджет начисляется в кассу (Р-40).
- Исключение из правила о владельце: накопленные заказы, планы, `NegativeMonthsInRow` и `Defeat` в `CompanyState` пишет `MonthCycleService`. Метрики он меняет только через `CompanyService.Change`.
- `MonthGoals`, `MonthGoalsSchedule` (`Core/Economy/`) — планы и бюджет по месяцам.
- `MonthReport` (`Core/Economy/`) — план и факт, `MonthSettlement`, касса до и после расчёта, метрики на конец месяца, `Defeat` (если месяц стал последним) и `Verdict` (`MonthVerdict`: `Success`, `PlanMissed`, `CashInMinus`, `Defeat`) — от него зависит реплика босса.
- `OpenVacancies` (`Core/Company/`) — открытые должности: доступны на этапе компании и никем не заняты (Р-43).
- `DefeatReason` (`None`, `NegativeCashMonths`, `BossTrustLost`), `DefeatRules` (`Core/Economy/`) — условия поражения из GDD, раздел 10. Доверие босса = 0 завершает игру сразу, не дожидаясь отчёта (Р-41). После поражения цикл ничего не считает.
- `IWorker` (`Vacancy`, `Traits`, `Salary`) и `IWorkforce` (`Members`) (`Core/Economy/`) — штат глазами экономики: определения вместо `Id`. Состав читается в конце каждой недели: нанятый на неделе N даёт выпуск уже за неделю N. Зарплата списывается за полный месяц всем, кто в штате на момент расчёта (Р-42).
- `CompanyWorkforce` (`Core/Economy/`) — реализация `IWorkforce` поверх `CompanyState.Employees`: находит должность и черты по `Id` в переданных списках определений (позже — через `ContentDatabase`). Неизвестный `Id` — исключение (ошибка контента).

### Ход игры и экраны месяца (F6)
- `GameFlow` (`Game/Flow/`) — единственный, кто переключает экраны в сцене `Game`. Сейчас: планёрка → собеседование → отчёт → планёрка. Экраны сообщают о кнопках событиями и о следующем экране не знают. `GameLost` вызывается после того, как игрок прочёл отчёт, или сразу, если доверие босса кончилось посреди недели.
- `BriefingScreen` (данные — `BriefingData`) и `MonthReportScreen` (данные — `MonthReport`). Данные передаёт `GameFlow` до показа.
- `UiNumbers` (`Game/Components/`) — единый вид чисел на экранах: разряды и знак.
- `PrototypeBalance` (`Game/Bootstrap/`) — **временные** числа экономики, до переноса в `BalanceConfig` (Р-23).

### Оффер, найм и отказы (F4)
- `OfferTier` (`BelowMin`, `AroundMin`, `AboveExpected`) и `RejectionKind` (`Template`, `Silence`, `Feedback`) (`Core/Offer/`): порядок значений фиксирован, по нему `BalanceConfig` хранит массивы.
- `Offer`: пустой `CandidateId` и отрицательная зарплата запрещены. `Rejection`: пустой `CandidateId` запрещён.
- `Employee`: `Id` (`emp_0001`) выдаёт `OfferService`, неделя найма начинается с первой (раньше — `ArgumentOutOfRangeException`), лояльность зажимается в `MinLoyalty`…`MaxLoyalty` (0–100, `Math.Clamp`). Штат хранит `CompanyState.Employees`. Пока `OfferService` держит и свой список, их связывает подписка `offerService.CandidateHired += companyService.AddEmployee`; свой список он уберёт при переходе (Р-33, Р-35).
- `OfferCalculator` (`Core/Offer/`): зарплата ступеней `BelowMin` и `AroundMin` считается от `Candidate.MinSalary`, ступени `AboveExpected` от `Candidate.ExpectedSalary`; результат умножается на множитель из `BalanceConfig` и округляется от половины вверх (`MidpointRounding.AwayFromZero`) (Р-30). `ExceedsBossCeiling` возвращает true, когда зарплата оффера больше `VacancyDefinition.SalaryMax`: это потолок босса (Р-29). Калькулятор состояние не меняет.
- `OfferService` (`Core/Offer/`): `MakeOffer(кандидаты раунда, id, ступень, вакансия, вид отказа)` возвращает `OfferStatus` (`Hired`, `HiredOverCeiling`, `Declined`, `UnknownCandidate`, `AlreadyHired`). Оффер берётся у `OfferCalculator`. Если зарплата ниже `MinSalary` кандидата, он отказывается и ничего не меняется (Р-36). Иначе сотрудник нанимается; при оффере выше потолка босса падает `BossTrust` (Р-37); остальным кандидатам раунда выдаётся отказ выбранного вида, повторно никому (Р-38). Метрики меняет через делегат `Action<MetricType, int>` (в игре это `CompanyService.Change`), неделю берёт через `Func<int>`. Состояние хранит в `Employees` и `Rejections`, события `CandidateHired`, `CandidateRejected`. `Preview` показывает оффер без изменений.
- `OfferSettings` (`Core/Offer/`): штраф доверия босса за оффер выше потолка, стартовая лояльность, изменение репутации по видам отказа. Числа временные, до переноса в `BalanceConfig` (Р-38).
- Изменение репутации за отказ берётся из `RejectionReputationDelta` (Р-32). Обратная связь стоит один непотраченный слот за кандидата (Р-34): `InterviewService.TrySpendSlots(1)`; `OfferService` его пока не вызывает.

---

## 6. Идентификаторы (`Id`)

- Формат: `<тип>_<имя>` в `lower_snake_case`, только латиница, цифры и `_`.
  Типы: `species_`, `trait_`, `signals_`, `question_`, `vacancy_`, `event_`, `star_`, `flag_`.
- Имя ассета = `Id`: `trait_conflict.asset`.
- `Id` **уникален** внутри своего типа.
- После слияния в `main` `Id` **не меняется никогда**: на него ссылаются сохранения и флаги. Нужно другое имя — меняем `NameKey`, а не `Id`.
- Сгенерированным кандидатам и сотрудникам `Id` выдаёт `Core` (`cand_0001`, `emp_0001`), не `Guid`: так игра с одним seed повторяется полностью.

---

## 7. Локализация

- Пакет **Unity Localization**, языки `ru` и `en`.
- Таблицы строк: `UI` (кнопки и экраны), `Content` (виды, черты, вакансии, имена), `Answers` (ответы кандидатов), `Events` (события и выборы).
- Формат ключа: `<область>.<id без префикса>.<поле>[.<номер>]`, `lower_snake_case`:
  - `trait.conflict.name`
  - `answer.conflict.personal.01`
  - `event.zombie_lunch.choice.02`
  - `ui.interview.ask_button`
- Подстановки в тексте — именованные: `{name}`, `{species}`, `{lastCompany}`, `{vacancy}`, `{salary}` (цифра из резюме), `{minSalary}` (настоящий минимум, только в честных ответах на зарплатный вопрос).
- Строка с подстановкой `{...}` помечается **Smart** в обоих языках, иначе игра упадёт с `FormatException` (проверяет `LocalizationFormatTests`).
- Ключи в ассетах видов и вакансий должны быть в таблице `Content` на обоих языках (проверяет `ContentKeysExistTests`).
- Новые строки удобно добавлять файлом: меню `MonstrInvest → Localization → Import TSV into …`, формат «ключ, русский, английский» через Tab. Готовые переводы импорт не меняет, Smart ставит сам. Файлы лежат в `Docs/Localization/`.
- Пишем сначала по-русски, английский добавляем вторым проходом (решение Р-8). Пустой перевод перед релизом — ошибка.
- **В UXML текста нет вообще.** Строки привязываются к элементам в коде: `UiText.Bind(element, key)` в методе `OnBind()` экрана. Ключ — константа в контроллере экрана: `private const string TitleKey = "ui.settings.title";`.
- `UiText` (`Game/Components/`) при смене языка сам обновляет все привязанные строки. Привязки экрана снимаются в `OnHidden()`.
- **Язык по умолчанию (Р-16):** язык системы, если это `ru` или `en`, иначе `en`. Выбранный язык хранится в `settings.json` (раздел 10.1).
- `PlayerPrefs` и стандартный Locale Selector из Unity Localization **не используем**: язык выбирает только `SettingsService`.

---

## 8. Связь Core и экранов

- `Core` сообщает об изменениях **C#-событиями** с именем в прошедшем времени: `event Action<Candidate> CandidateHired`, `event Action<int> WeekEnded`.
- **Экраны** (наследники `ScreenBase`) подписываются на события в `OnShown()` и **обязательно** отписываются в `OnHidden()`. `OnEnable` / `OnDisable` у экранов занимает `ScreenBase`, наследники их не переопределяют (почему — раздел 9).
- **Остальные `MonoBehaviour`** (не экраны) подписываются в `OnEnable` и отписываются в `OnDisable`.
- Экран вызывает только публичные методы сервисов `Core`. Правил игры в контроллерах экранов нет.
- `UnityEvent` в `Core` не используем.

---

## 9. UI Toolkit

| Правило | Пример |
|---|---|
| Экран = UXML + USS + контроллер с одинаковым именем | `InterviewScreen.uxml`, `InterviewScreen.uss`, `InterviewScreen.cs` |
| На сцене один `PanelRenderer` с `UI/GameRoot.uxml`; экраны показывает `ScreenRouter`. `UIDocument` в Unity 6.6 устарел — не используем | |
| Контроллер экрана наследует `ScreenBase` (`Game/Components/`) | `public sealed class SettingsScreen : ScreenBase` |
| Имена элементов (`name`) — `kebab-case` | `name="ask-button"` |
| Элементы ищем **один раз** в методе `Bind()` и только по константам | `private const string AskButton = "ask-button";` → `_root.Q<Button>(AskButton)` |
| Классы USS — `kebab-case`, вложенные части через `__` | `.resume-card`, `.resume-card__title` |
| Цвета, шрифты и размеры — только через переменные из `Styles/Variables.uss` | `color: var(--color-ink);` |
| Никаких inline-стилей в UXML (`style="..."`) | Всё в USS |
| У каждого экрана один владелец — автор фичи | Чужой UXML правим только после разговора |
| Шрифт — только **динамический** Font Asset | Статические Font Asset в 6.6 не поддерживаются новым генератором текста |
| Исходный файл шрифта (`UI/Fonts/*.ttf`) не удаляем | Динамический Font Asset без него в сборке не работает; источник шрифта записан в `Docs/CREDITS.md` |

### Жизненный цикл экрана
| Метод `ScreenBase` | Когда вызывается | Что делать в наследнике |
|---|---|---|
| `OnBind()` | Разметка экрана загружена, элементы можно искать | Найти элементы через `Q<>()` по константам, привязать строки `UiText.Bind`, подписать кнопки |
| `OnShown()` | Экран стал видимым | Подписаться на события `Core`, обновить данные на экране |
| `OnHidden()` | Экран скрыли | Отписаться от событий `Core`, снять привязки `UiText` |

- `ScreenBase` сам занимает `OnEnable` / `OnDisable`: Unity может вызвать `OnDisable` раньше, чем экран привязан к разметке, и без защиты в базовом классе будет `NullReferenceException`.
- Перезагрузку UI (`PanelRenderer.RegisterUIReloadCallback`) слушает **только** `ScreenRouter`. После перезагрузки он заново вызывает `OnBind()` у экранов. Сами экраны на `PanelRenderer` не подписываются.

---

## 10. Сохранения (с альфы)

- Сохраняем `SaveData` — отдельные `[Serializable]` классы-«снимки» с публичными полями (`SaveVersion`, `CompanyState`, `Seed`, `RandomState`).
- В сохранении только `Id` и числа, никаких ссылок на ассеты.
- Поле `SaveVersion` (`int`) увеличиваем при каждом изменении формата.
- Файл — в `Application.persistentDataPath`. JsonUtility или Newtonsoft — решим перед альфой.

## 10.1. Настройки приложения (F2)

- Файл `settings.json` в `Application.persistentDataPath`, **отдельно** от сохранений игры: новая игра не сбрасывает настройки.
- `GameSettings` (`Core/Settings/`) — `[Serializable]`-снимок с публичными полями, как DTO сохранений:

| Поле | Тип | Значения |
|---|---|---|
| `Version` | `int` | Растёт при каждом изменении формата |
| `Language` | `string` | `"ru"` или `"en"` |
| `MasterVolume` | `float` | от 0 до 1 |
| `Fullscreen` | `bool` | |

- `SettingsService` (`Core/Settings/`) — **единственный** способ менять настройки. После изменения сообщает событие `SettingsChanged`.
- `ISettingsStorage` (`Core/Settings/`) — интерфейс чтения и записи. Реализация с файлом — в `Game/Settings/`. Так `Core` не зависит от файловой системы, а в тестах подставляется хранилище в памяти.
- Применение настроек (язык, режим окна, громкость) — в `Game/Settings/`, по событию `SettingsChanged`.
- Файла нет или он повреждён → берём значения по умолчанию (язык — по Р-16) и сохраняем новый файл.

---

## 11. Отладка

- Все отладочные настройки — в одном ассете `DebugSettings` (`Data/Balance/DebugSettings.asset`): показать скрытые черты, промотать неделю, зафиксировать seed.
- Код отладки — под `#if UNITY_EDITOR || DEVELOPMENT_BUILD`. В релизной сборке его нет.

---

## 12. Тесты

- Любая публичная логика в `Core` — с тестом в `Tests/EditMode/`.
- Имя теста: `Метод_Условие_Ожидание` → `Range_WhenMaxNotGreaterThanMin_Throws`.
- В тестах всегда фиксированный seed. Тест, который то проходит, то падает, — ошибка в тесте или в коде.
- Перед каждым PR: **Test Runner → EditMode → Run All**, всё зелёное.

---

## 13. Git и ревью

- Ветки: у каждого постоянная `dev/<имя>` (Р-14). Каждый день перед работой — `git merge main` в свою ветку.
- В `main` — только через Pull Request с одобрением второго разработчика. Прямой push в `main` закрыт.
- Сообщения коммитов на английском, в стиле Conventional Commits: `feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`.
- `ProjectSettings/` и `Packages/` меняем **отдельным PR** и заранее предупреждаем второго.
- Сцену `Game`, `Bootstrap`, `GameRoot.uxml`, `ScreenBase` и `ScreenRouter` правит только владелец F0b; остальные просят его.

### Чек-лист PR (автор проверяет сам, ревьюер — ещё раз)
- [ ] Проект открывается, в Console нет красных ошибок
- [ ] Все тесты EditMode зелёные
- [ ] У каждого нового файла и папки есть `.meta`
- [ ] Нет лишних файлов (`ProjectSettings/`, `Packages/` — только если PR про них)
- [ ] Код соответствует этому документу (имена, папки, сборки, никаких «магических чисел»)
- [ ] Новые тексты — ключами в таблицах локализации, есть русский вариант
- [ ] Если поменялась модель данных — обновлён `Docs/data-model.md` и версия в шапке
