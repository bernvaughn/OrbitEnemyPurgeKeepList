using System;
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
        public void Version_is_0_1_1()
        {
            Assert.Equal(new Version(0, 1, 1), Version.Parse(MyPluginInfo.PLUGIN_VERSION));
        }
    }
}
