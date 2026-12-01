using EVoting.Api.Infrastructure.Entities;

namespace EVoting.Api.Services
{
    /// <summary>
    /// Option "Events:AllowConcurrentRepresentative" (appsettings, default false): several Representative elections may be open
    /// at the same time (e.g. Rep Assembly 1 8:00-17:00 and Rep Assembly 2 9:00-17:00 at different venues). A General Assembly is
    /// always alone. Off = the old single-open behaviour everywhere.
    /// Cross-voting stays impossible: the voter token names one election and the cast re-checks the voter's branch; the
    /// one-branch-per-Representative-election-per-year rule means a voter's branch leads to exactly one open election.
    /// </summary>
    public static class ConcurrentEvents
    {
        public const string ConfigKey = "Events:AllowConcurrentRepresentative";

        /// <summary>Answer code of GET /events/current when several elections are open and no eventId was asked.</summary>
        public const string MultipleOpenCode = "MULTIPLE_OPEN";

        public static bool Allowed(IConfiguration config) => config.GetValue(ConfigKey, false);

        /// <summary>May an election of type <paramref name="a"/> be open while one of type <paramref name="b"/> is open?</summary>
        public static bool MayRunTogether(string? a, string? b, bool allowed) =>
            allowed && a == EventTypes.Representative && b == EventTypes.Representative;

        /// <summary>
        /// The open elections a voter of <paramref name="branchId"/> belongs to. More than one means the branch rule was bypassed
        /// (legacy data): the caller must refuse rather than guess.
        /// </summary>
        public static List<EventEntity> ForBranch(IEnumerable<EventEntity> open, int? branchId) =>
            branchId == null ? new() : open.Where(e => e.EventBranches.Any(b => b.BranchId == branchId)).ToList();
    }
}
