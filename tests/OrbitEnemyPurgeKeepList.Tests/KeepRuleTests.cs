using Xunit;

namespace OrbitEnemyPurgeKeepList.Tests
{
    public class KeepRuleTests
    {
        private static readonly string[] Parents = { "Environment", "HungToDryJumpingSpider(Clone)" };

        [Fact]
        public void Matches_own_name()
        {
            var keep = KeepList.Parse("skin");
            Assert.Equal("Skin", KeepRule.FindMatch(keep, "Skin", "Other", Parents));
        }

        [Fact]
        public void Matches_enemy_name()
        {
            var keep = KeepList.Parse("Jumping Spider");
            Assert.Equal("Jumping Spider", KeepRule.FindMatch(keep, "skin", "Jumping Spider", Parents));
        }

        [Fact]
        public void Matches_parent_name()
        {
            var keep = KeepList.Parse("Environment");
            Assert.Equal("Environment", KeepRule.FindMatch(keep, "skin", "x", Parents));
        }

        [Fact]
        public void Matches_parent_with_clone_suffix()
        {
            var keep = KeepList.Parse("HungToDryJumpingSpider");
            Assert.True(KeepRule.IsKept(keep, "skin", null, Parents));
        }

        [Fact]
        public void No_match_returns_null()
        {
            var keep = KeepList.Parse("Nutcracker");
            Assert.Null(KeepRule.FindMatch(keep, "skin", "Hoarding bug", Parents));
            Assert.False(KeepRule.IsKept(keep, "skin", "Hoarding bug", Parents));
        }

        [Fact]
        public void Empty_keep_list_keeps_nothing()
        {
            Assert.False(KeepRule.IsKept(KeepList.Parse(""), "skin", "x", Parents));
            Assert.False(KeepRule.IsKept(null, "skin", "x", Parents));
        }

        [Fact]
        public void Null_or_empty_parents_are_fine()
        {
            var keep = KeepList.Parse("Environment");
            Assert.False(KeepRule.IsKept(keep, "skin", "x", null));
            Assert.False(KeepRule.IsKept(keep, "skin", "x", new string[0]));
            Assert.True(KeepRule.IsKept(KeepList.Parse("skin"), "skin", "x", null));
        }
    }
}
