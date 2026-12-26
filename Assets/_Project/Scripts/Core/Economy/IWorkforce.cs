using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Штат компании на текущий момент. Месячный цикл спрашивает состав каждую неделю,
    /// поэтому нанятый в середине месяца сотрудник начинает работать со следующей недели,
    /// а уволенный перестаёт сразу.
    /// </summary>
    public interface IWorkforce
    {
        IReadOnlyList<IWorker> Members { get; }
    }
}
