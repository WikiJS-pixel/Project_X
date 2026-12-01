namespace MonstrInvest.Game
{
    /// <summary>
    /// ВРЕМЕННО (до F1): кандидат для проверки экрана собеседования.
    /// Удалить вместе с папкой Screens/Stub, когда появится настоящий Candidate.
    /// </summary>
    public sealed class StubCandidate
    {
        public StubCandidate(string id, bool hasPreviousJob)
        {
            Id = id;
            HasPreviousJob = hasPreviousJob;
        }

        public string Id { get; }

        public bool HasPreviousJob { get; }
    }
}
