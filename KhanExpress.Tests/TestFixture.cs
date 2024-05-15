using KhanExpress.SPA.Database;
using Xunit;

namespace KhanExpress.Tests
{
    [CollectionDefinition("TestFixture")]
    public class TestFixtureCollection : ICollectionFixture<TestFixture>
    {

    }

    public class TestFixture
    {
        public TestFixture()
        {
            Context = new ApplicationDbContext();
        }

        public ApplicationDbContext Context { get; set; }
    }
}
