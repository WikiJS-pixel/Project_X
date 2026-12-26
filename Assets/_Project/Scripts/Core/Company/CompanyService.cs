using System;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Меняет CompanyState: метрики, ход времени, штат, флаги и кулдауны.
    /// Мораль, репутация и доверие босса держатся в диапазоне 0–100, касса может быть отрицательной.
    /// </summary>
    public sealed class CompanyService
    {
        public const int MinMetric = 0;
        public const int MaxMetric = 100;

        private readonly GameCalendar _calendar;

        public CompanyService(GameCalendar calendar, CompanyState state)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            State = state ?? throw new ArgumentNullException(nameof(state));
        }

        public CompanyState State { get; }

        /// <summary>Метрика изменилась: какая, было, стало. Не вызывается, если значение не поменялось.</summary>
        public event Action<MetricType, int, int> MetricChanged;

        /// <summary>Неделя закончилась (номер завершённой недели).</summary>
        public event Action<int> WeekEnded;

        /// <summary>Месяц закончился (номер завершённого месяца). Вызывается после WeekEnded последней недели.</summary>
        public event Action<int> MonthEnded;

        /// <summary>Началась новая неделя (её номер). Состояние уже обновлено.</summary>
        public event Action<int> WeekStarted;

        /// <summary>Начался новый месяц (его номер). Вызывается после WeekStarted первой недели.</summary>
        public event Action<int> MonthStarted;

        /// <summary>Сменился этап компании (новый этап).</summary>
        public event Action<int> StageChanged;

        /// <summary>В штате новый сотрудник. Вызывается, когда он уже в State.Employees.</summary>
        public event Action<Employee> EmployeeAdded;

        /// <summary>Новая компания: первая неделя, стартовые значения метрик.</summary>
        public static CompanyService CreateNew(
            GameCalendar calendar,
            int startCash,
            int startMorale,
            int startReputation,
            int startBossTrust)
        {
            if (calendar == null)
            {
                throw new ArgumentNullException(nameof(calendar));
            }

            var state = new CompanyState
            {
                Week = GameCalendar.FirstWeek,
                Stage = calendar.GetStage(GameCalendar.FirstWeek),
                Cash = startCash,
                Morale = Math.Clamp(startMorale, MinMetric, MaxMetric),
                Reputation = Math.Clamp(startReputation, MinMetric, MaxMetric),
                BossTrust = Math.Clamp(startBossTrust, MinMetric, MaxMetric),
            };

            return new CompanyService(calendar, state);
        }

        public int Get(MetricType metric)
        {
            switch (metric)
            {
                case MetricType.Cash:
                    return State.Cash;
                case MetricType.Morale:
                    return State.Morale;
                case MetricType.Reputation:
                    return State.Reputation;
                case MetricType.BossTrust:
                    return State.BossTrust;
                default:
                    throw new ArgumentOutOfRangeException(nameof(metric), metric, "Неизвестная метрика.");
            }
        }

        /// <summary>Меняет метрику на delta. Мораль, репутация и доверие остаются в диапазоне 0–100.</summary>
        public void Change(MetricType metric, int delta)
        {
            int oldValue = Get(metric);
            long raw = (long)oldValue + delta;

            int newValue = metric == MetricType.Cash
                ? (int)Math.Clamp(raw, int.MinValue, int.MaxValue)
                : (int)Math.Clamp(raw, MinMetric, MaxMetric);

            if (newValue == oldValue)
            {
                return;
            }

            Set(metric, newValue);
            MetricChanged?.Invoke(metric, oldValue, newValue);
        }

        /// <summary>
        /// Завершает текущую неделю и начинает следующую. Порядок событий:
        /// WeekEnded, MonthEnded (если месяц закончился), затем состояние обновляется,
        /// WeekStarted, MonthStarted (если начался месяц), StageChanged (если сменился этап).
        /// </summary>
        public void EndWeek()
        {
            int endedWeek = State.Week;
            int endedMonth = _calendar.GetMonth(endedWeek);
            bool monthEnded = _calendar.IsLastWeekOfMonth(endedWeek);

            WeekEnded?.Invoke(endedWeek);

            if (monthEnded)
            {
                MonthEnded?.Invoke(endedMonth);
            }

            State.Week = endedWeek + 1;
            int newStage = _calendar.GetStage(State.Week);
            bool stageChanged = newStage != State.Stage;
            State.Stage = newStage;

            WeekStarted?.Invoke(State.Week);

            if (_calendar.IsFirstWeekOfMonth(State.Week))
            {
                MonthStarted?.Invoke(_calendar.GetMonth(State.Week));
            }

            if (stageChanged)
            {
                StageChanged?.Invoke(newStage);
            }
        }

        /// <summary>
        /// Принимает сотрудника в штат (Р-33). Один Id и один кандидат — только один раз:
        /// повтор означает ошибку в вызывающем коде, а не ситуацию в игре.
        /// </summary>
        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            foreach (Employee existing in State.Employees)
            {
                if (existing.Id == employee.Id)
                {
                    throw new InvalidOperationException($"Сотрудник {employee.Id} уже в штате.");
                }

                if (existing.CandidateSnapshot.Id == employee.CandidateSnapshot.Id)
                {
                    throw new InvalidOperationException($"Кандидат {employee.CandidateSnapshot.Id} уже нанят как {existing.Id}.");
                }
            }

            State.Employees.Add(employee);
            EmployeeAdded?.Invoke(employee);
        }

        public bool HasFlag(string flag)
        {
            CheckId(flag, nameof(flag));
            return State.Flags.Contains(flag);
        }

        /// <summary>Устанавливает флаг. Повторная установка ничего не меняет.</summary>
        public void SetFlag(string flag)
        {
            CheckId(flag, nameof(flag));

            if (!State.Flags.Contains(flag))
            {
                State.Flags.Add(flag);
            }
        }

        public void ClearFlag(string flag)
        {
            CheckId(flag, nameof(flag));
            State.Flags.Remove(flag);
        }

        /// <summary>Сколько недель осталось до повтора события. 0, если кулдауна нет.</summary>
        public int GetCooldown(string eventId)
        {
            CheckId(eventId, nameof(eventId));
            EventCooldown cooldown = FindCooldown(eventId);
            return cooldown == null ? 0 : cooldown.WeeksLeft;
        }

        /// <summary>Задаёт кулдаун события. Ноль или меньше снимает его.</summary>
        public void SetCooldown(string eventId, int weeks)
        {
            CheckId(eventId, nameof(eventId));
            EventCooldown existing = FindCooldown(eventId);

            if (weeks <= 0)
            {
                if (existing != null)
                {
                    State.EventCooldowns.Remove(existing);
                }

                return;
            }

            if (existing == null)
            {
                State.EventCooldowns.Add(new EventCooldown { EventId = eventId, WeeksLeft = weeks });
            }
            else
            {
                existing.WeeksLeft = weeks;
            }
        }

        private EventCooldown FindCooldown(string eventId)
        {
            foreach (EventCooldown cooldown in State.EventCooldowns)
            {
                if (cooldown.EventId == eventId)
                {
                    return cooldown;
                }
            }

            return null;
        }

        private static void CheckId(string id, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Id не может быть пустым.", parameterName);
            }
        }

        private void Set(MetricType metric, int value)
        {
            switch (metric)
            {
                case MetricType.Cash:
                    State.Cash = value;
                    break;
                case MetricType.Morale:
                    State.Morale = value;
                    break;
                case MetricType.Reputation:
                    State.Reputation = value;
                    break;
                case MetricType.BossTrust:
                    State.BossTrust = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(metric), metric, "Неизвестная метрика.");
            }
        }
    }
}