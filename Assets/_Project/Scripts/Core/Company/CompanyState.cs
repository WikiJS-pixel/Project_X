using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Состояние компании. Меняет его CompanyService, остальные читают.
    /// Исключение — планы и счётчики месяца: их ведёт MonthCycleService.
    /// Лог причин (CauseRecord) добавим с F5.
    /// </summary>
    [Serializable]
    public sealed class CompanyState
    {
        /// <summary>Номер недели с 1. Месяц и этап считает GameCalendar.</summary>
        public int Week;

        public int Stage;

        /// <summary>Может быть отрицательной.</summary>
        public int Cash;

        /// <summary>0–100.</summary>
        public int Morale;

        /// <summary>0–100.</summary>
        public int Reputation;

        /// <summary>0–100. Ноль означает поражение.</summary>
        public int BossTrust;

        /// <summary>Цель продаж на текущий месяц.</summary>
        public int SalesPlan;

        /// <summary>Цель отгрузок на текущий месяц.</summary>
        public int ShipmentPlan;

        /// <summary>
        /// Продано заказов с начала месяца. Дробное: целые заказы считаются только в отчёте.
        /// Копит MonthCycleService и он же обнуляет после расчёта.
        /// </summary>
        public float MonthSoldOrders;

        /// <summary>Отгружено заказов с начала месяца. См. MonthSoldOrders.</summary>
        public float MonthShippedOrders;

        /// <summary>
        /// Сколько месячных отчётов подряд закрылись с минусовой кассой.
        /// Два подряд — поражение (DefeatRules).
        /// </summary>
        public int NegativeMonthsInRow;

        /// <summary>Причина поражения. None — игра продолжается.</summary>
        public DefeatReason Defeat;

        /// <summary>
        /// Сотрудники в порядке найма. Добавлять только через CompanyService.AddEmployee (Р-33).
        /// </summary>
        public List<Employee> Employees = new List<Employee>();

        /// <summary>
        /// Установленные флаги. Список, а не HashSet: HashSet Unity не сериализует вовсе
        /// (при сохранении флаги пропали бы молча). Работать только через CompanyService.
        /// </summary>
        public List<string> Flags = new List<string>();

        /// <summary>
        /// Кулдауны событий. Список записей, а не Dictionary: так состояние сериализуется
        /// и JsonUtility, и Newtonsoft. Работать только через CompanyService.
        /// </summary>
        public List<EventCooldown> EventCooldowns = new List<EventCooldown>();
    }
}