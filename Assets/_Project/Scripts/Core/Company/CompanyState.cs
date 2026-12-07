using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Состояние компании. Меняет его только CompanyService, остальные читают.
    /// Список сотрудников (Employee, F4) и лог причин (CauseRecord, F5) добавим,
    /// когда появятся эти типы.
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