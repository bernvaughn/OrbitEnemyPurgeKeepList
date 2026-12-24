using OrbitEnemyPurgeKeepList;
using Xunit;

namespace OrbitEnemyPurgeKeepList.Tests
{
    public class PluginInfoTests
    {
        [Fact]
        public void Guid_is_expected()
        {
            Assert.Equal("com.bernvaughn.orbitenemypurgekeeplist", MyPluginInfo.PLUGIN_GUID);
        }

        [Fact]
        public void Version_has_three_parts()
        {
            Assert.Matches(@"^\d+\.\d+\.\d+$", MyPluginInfo.PLUGIN_VERSION);
        }
    }
}
