using System;

namespace MonstrInvest.Core
{
    /// <summary>Сколько недель осталось до того, как событие сможет повториться.</summary>
    [Serializable]
    public sealed class EventCooldown
    {
        public string EventId;

        public int WeeksLeft;
    }
}
