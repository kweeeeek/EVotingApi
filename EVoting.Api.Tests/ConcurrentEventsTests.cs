using EVoting.Api.Infrastructure.Entities;
using EVoting.Api.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace EVoting.Api.Tests
{
    /// <summary>Option Events:AllowConcurrentRepresentative (ConcurrentEvents): which elections may be open together.</summary>
    public class ConcurrentEventsTests
    {
        private const string Rep = EventTypes.Representative, Ga = EventTypes.GeneralAssembly;

        [Fact]
        public void Off_nothing_runs_together()
        {
            Assert.False(ConcurrentEvents.MayRunTogether(Rep, Rep, allowed: false));
            Assert.False(ConcurrentEvents.MayRunTogether(Ga, Ga, allowed: false));
        }

        [Fact]
        public void On_only_two_Representative_elections_run_together()
        {
            Assert.True(ConcurrentEvents.MayRunTogether(Rep, Rep, allowed: true));
            Assert.False(ConcurrentEvents.MayRunTogether(Rep, Ga, allowed: true));
            Assert.False(ConcurrentEvents.MayRunTogether(Ga, Rep, allowed: true));
            Assert.False(ConcurrentEvents.MayRunTogether(Ga, Ga, allowed: true));
            Assert.False(ConcurrentEvents.MayRunTogether(null, Rep, allowed: true));
        }

        [Fact]
        public void Option_defaults_to_off_and_reads_the_setting()
        {
            Assert.False(ConcurrentEvents.Allowed(new ConfigurationBuilder().Build()));
            var on = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { [ConcurrentEvents.ConfigKey] = "true" }).Build();
            Assert.True(ConcurrentEvents.Allowed(on));
        }

        [Fact]
        public void A_branch_leads_to_its_own_open_election_only()
        {
            var repA = Event(1, 10, 11);
            var repB = Event(2, 20);
            var open = new[] { repA, repB };

            Assert.Equal(new[] { 1 }, ConcurrentEvents.ForBranch(open, 11).Select(e => e.EventId));
            Assert.Equal(new[] { 2 }, ConcurrentEvents.ForBranch(open, 20).Select(e => e.EventId));
            Assert.Empty(ConcurrentEvents.ForBranch(open, 99));
            Assert.Empty(ConcurrentEvents.ForBranch(open, null));
        }

        [Fact]
        public void A_branch_in_two_open_elections_is_reported_as_two()
        {
            var open = new[] { Event(1, 10), Event(2, 10) };
            Assert.Equal(2, ConcurrentEvents.ForBranch(open, 10).Count);
        }

        private static EventEntity Event(int id, params int[] branchIds) => new()
        {
            EventId = id,
            EventType = Rep,
            EventBranches = branchIds.Select(b => new EventBranchEntity { EventId = id, BranchId = b }).ToList()
        };
    }
}
