using Xunit;

namespace OrbitEnemyPurgeKeepList.Tests
{
    public class ReleaseRuleTests
    {
        [Theory]
        [InlineData("SwitchMapMonitorPurpose")]
        [InlineData("SetShipReadyToLand")]
        [InlineData("StartGame")]
        public void OrbitTriggersRelease(string trigger)
        {
            Assert.True(ReleaseRule.IsOrbitTrigger(trigger));
            Assert.True(ReleaseRule.ShouldRelease(trigger, true, true, HeldState.Wrapped));
        }

        [Theory]
        [InlineData("LandShip")]
        [InlineData("")]
        [InlineData(null)]
        public void OtherTriggersDoNotRelease(string trigger)
        {
            Assert.False(ReleaseRule.IsOrbitTrigger(trigger));
            Assert.False(ReleaseRule.ShouldRelease(trigger, true, true, HeldState.Wrapped));
        }

        [Fact]
        public void NotInOrbitDoesNotRelease()
        {
            Assert.False(ReleaseRule.ShouldRelease("StartGame", false, true, HeldState.Wrapped));
        }

        [Fact]
        public void ConfigOffDoesNotRelease()
        {
            Assert.False(ReleaseRule.ShouldRelease("StartGame", true, false, HeldState.Wrapped));
        }

        [Fact]
        public void NoHeldStateDoesNotRelease()
        {
            Assert.False(ReleaseRule.ShouldRelease("StartGame", true, true, HeldState.None));
        }

        [Theory]
        [InlineData(HeldState.Wrapped)]
        [InlineData(HeldState.Hung)]
        [InlineData(HeldState.Buried)]
        [InlineData(HeldState.Dormant)]
        [InlineData(HeldState.Wrapped | HeldState.Hung)]
        [InlineData(HeldState.Buried | HeldState.Dormant)]
        public void EachHeldStateReleases(HeldState state)
        {
            Assert.True(ReleaseRule.ShouldRelease("SetShipReadyToLand", true, true, state));
        }

        [Fact]
        public void CancelEnemyHoldNeedsAllThree()
        {
            Assert.True(ReleaseRule.ShouldCancelEnemyHold("StartGame", true, true));
            Assert.False(ReleaseRule.ShouldCancelEnemyHold("StartGame", false, true));
            Assert.False(ReleaseRule.ShouldCancelEnemyHold("StartGame", true, false));
            Assert.False(ReleaseRule.ShouldCancelEnemyHold("Other", true, true));
            Assert.False(ReleaseRule.ShouldCancelEnemyHold(null, true, true));
        }
    }
}
