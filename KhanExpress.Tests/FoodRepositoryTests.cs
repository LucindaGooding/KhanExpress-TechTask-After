using Xunit;
using Microsoft.EntityFrameworkCore;
using KhanExpress.Data;
using KhanExpress.Data.Repositories;
using KhanExpress.Core.Models;
using System.Threading.Tasks;
using System.Linq;

public class FoodRepositoryTests
{
    private ApplicationDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) //Unique DB as In-Memory causes issues
        .Options;

        var context = new ApplicationDbContext(options);

        // Seed the database
        context.Curries.AddRange(
            new Curry { Id = 1, Name = "Beef Madras", Price = 5.00m },
            new Curry { Id = 2, Name = "Chicken Biryani", Price = 7.00m }
        );

        context.Rices.AddRange(
            new Rice { Id = 101, Name = "Pilau", Price = 3.50m },
            new Rice { Id = 102, Name = "Egg Fried", Price = 3.50m }
        );

        context.Naans.AddRange(
            new Naan { Id = 201, Name = "Gluten Free", Price = 3.50m },
            new Naan { Id = 202, Name = "Peshwari", Price = 4.50m }
        );

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task GetCurriesAsync_ShouldReturnAllCurries()
    {
        var context = GetInMemoryDbContext();
        var repo = new FoodRepository(context);

        var curries = await repo.GetCurriesAsync();

        Assert.Equal(2, curries.Count);
        Assert.Contains(curries, c => c.Name == "Beef Madras");
    }

    [Fact]
    public async Task GetFoodItemByIdAsync_ShouldReturnCorrectItem()
    {
        var context = GetInMemoryDbContext();
        var repo = new FoodRepository(context);

        var curry = await repo.GetFoodItemByIdAsync<Curry>(2);

        Assert.NotNull(curry);
        Assert.Equal("Chicken Biryani", curry!.Name);
    }

    [Fact]
    public async Task GetRicesAsync_ShouldReturnAllRices()
    {
        var context = GetInMemoryDbContext();
        var repo = new FoodRepository(context);

        var rices = await repo.GetRicesAsync();

        Assert.Equal(2, rices.Count);
        Assert.Contains(rices, r => r.Name == "Pilau");
    }

    [Fact]
    public async Task GetNaansAsync_ShouldReturnAllNaans()
    {
        var context = GetInMemoryDbContext();
        var repo = new FoodRepository(context);

        var naans = await repo.GetNaansAsync();

        Assert.Equal(2, naans.Count);
        Assert.Contains(naans, n => n.Name == "Peshwari");
    }
}
