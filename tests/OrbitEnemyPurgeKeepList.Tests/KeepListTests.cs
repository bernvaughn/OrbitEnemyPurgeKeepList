using Xunit;

namespace OrbitEnemyPurgeKeepList.Tests
{
    public class KeepListTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(" , ,, ")]
        public void Empty_list_matches_nothing(string csv)
        {
            var k = KeepList.Parse(csv);
            Assert.True(k.IsEmpty);
            Assert.False(k.Matches("Spider", "Spider(Clone)"));
            Assert.False(k.Matches("", null));
        }

        [Fact]
        public void Spaces_around_names_are_ignored()
        {
            var k = KeepList.Parse("  Pet Spider  ,  Bob ");
            Assert.Equal(2, k.Count);
            Assert.True(k.Contains("Pet Spider"));
            Assert.True(k.Contains("  Bob"));
        }

        [Fact]
        public void Case_is_ignored()
        {
            var k = KeepList.Parse("pet spider");
            Assert.True(k.Contains("PET SPIDER"));
        }

        [Fact]
        public void Clone_suffix_is_ignored_on_entry_and_name()
        {
            var k = KeepList.Parse("Spider (Clone), Bob");
            Assert.True(k.Contains("Spider"));
            Assert.True(k.Contains("Spider(Clone)"));
            Assert.True(k.Contains(" Spider (clone) "));
            Assert.True(k.Contains("Bob(Clone)"));
        }

        [Fact]
        public void Empty_entries_are_dropped()
        {
            var k = KeepList.Parse(",,a,,");
            Assert.Equal(1, k.Count);
            Assert.True(k.Contains("a"));
            Assert.False(k.Contains(""));
        }

        [Fact]
        public void Entry_that_is_only_clone_is_dropped()
        {
            Assert.True(KeepList.Parse("(Clone)").IsEmpty);
        }

        [Fact]
        public void Duplicates_collapse()
        {
            var k = KeepList.Parse("Bob, bob , BOB(Clone)");
            Assert.Equal(1, k.Count);
        }

        [Fact]
        public void Matches_by_either_name()
        {
            var k = KeepList.Parse("Bob");
            Assert.True(k.Matches("Bob", "Other(Clone)"));
            Assert.True(k.Matches("Other", "Bob(Clone)"));
            Assert.False(k.Matches("Other", "Another(Clone)"));
            Assert.False(k.Matches(null, null));
        }

        [Fact]
        public void Default_has_eight_names()
        {
            Assert.Equal(8, KeepList.Parse(KeepList.DefaultCsv).Count);
        }

        [Theory]
        [InlineData("Jumping Spider")]
        [InlineData("HungToDryJumpingSpider(Clone)")]
        [InlineData("bunker spider")]
        [InlineData("SandSpider(Clone)")]
        [InlineData("Hoarding bug")]
        [InlineData("HoarderBug(Clone)")]
        [InlineData("Business Goo")]
        [InlineData("business goo")]
        [InlineData("GoodForBusiness_Goo(Clone)")]
        public void Default_keeps(string name)
        {
            Assert.True(KeepList.Parse(KeepList.DefaultCsv).Contains(name));
        }

        [Theory]
        [InlineData("Polter Bug")]
        [InlineData("PolterBug(Clone)")]
        [InlineData("MouthDog")]
        [InlineData("Flowerman")]
        public void Default_does_not_keep(string name)
        {
            Assert.False(KeepList.Parse(KeepList.DefaultCsv).Contains(name));
        }

        [Fact]
        public void Only_one_clone_suffix_is_stripped()
        {
            var k = KeepList.Parse("Bob");
            Assert.False(k.Contains("Bob(Clone)(Clone)"));
        }
    }
}
