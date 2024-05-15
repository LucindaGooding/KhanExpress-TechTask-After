using KhanExpress.SPA.Database;
using KhanExpress.SPA.Services;
using Xunit;

namespace KhanExpress.Tests
{
    [Collection("TestFixture")]
    public class CurryServiceTests
    {
        private ApplicationDbContext _context;

        public CurryServiceTests(TestFixture fixture)
        {
            _context = fixture.Context;
        }

        [Fact]
        public void Test1()
        {
            var sut = new CurryService(_context);

            var result = sut.GetCurries();


        }
    }
}
