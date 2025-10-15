using KhanExpress.Data;
using KhanExpress.Data.Repositories;
using KhanExpress.Core.Enums;
using KhanExpress.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace KhanExpress.SPA
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();

            // Register DbContext with InMemory database
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("KhanExpressDb"));

            // Register repository
            builder.Services.AddScoped<IFoodRepository, FoodRepository>();

            var app = builder.Build();

            // Seed the in-memory database
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Only seed if empty
                if (!context.Curries.Any())
                {
                    context.Curries.AddRange(
                     new Curry { Id = 1, Name = "Beef Madras", Description = "Tender beef simmered in a bold, fiery curry sauce made with tomatoes, onions, and a robust blend of South Indian spices. Rich in chilli heat and deep, smoky flavour, this curry delivers an intense, tangy warmth with earthy notes of cumin, mustard seeds, and tamarind for a powerful, satisfying finish.", ImageUrl = "images/curry/beefMadras.png", Price = 5.00m, SpiceLevel = SpiceLevel.Hot, IsVegetarian = false, IsVegan = false, IsGlutenFree = false, ContainsNuts = true },
                     new Curry { Id = 2, Name = "Chicken Biryani", Description = "Aromatic chicken cooked in a rich, spiced masala with caramelised onions, yoghurt, and traditional Indian spices. Tender pieces of chicken are simmered in a deep, flavourful curry infused with cardamom, cloves, cinnamon, and fresh herbs, offering a warm, fragrant heat and a savoury, comforting finish.", ImageUrl = "images/curry/chickenBiryani.png", Price = 7.00m, SpiceLevel = SpiceLevel.Medium, IsVegetarian = false, IsVegan = false, IsGlutenFree = false, ContainsNuts = false },
                     new Curry { Id = 3, Name = "Vegetable Rogan Josh", Description = "A hearty medley of vegetables cooked in a rich, aromatic tomato-based sauce, infused with Kashmiri chilli, garlic, and warming spices. This deep, flavoursome curry balances gentle heat with layers of sweet, smoky paprika and fragrant herbs, creating a vibrant, comforting dish full of bold, traditional Rogan Josh character.", ImageUrl = "images/curry/vegetableRoganJosh.png", Price = 5.00m, SpiceLevel = SpiceLevel.Mild, IsVegetarian = true, IsVegan = true, IsGlutenFree = true, ContainsNuts = false}
                 );

                    context.Rices.AddRange(
                        new Rice { Id = 1, Name = "Pilau", Description = "Fragrant basmati rice cooked with subtle spices and aromatic herbs. Lightly seasoned with cumin and cloves, this delicate rice is fluffy, flavourful, and the perfect accompaniment to any curry.", ImageUrl = "images/rice/pilau.png", Price = 3.50m, IsVegetarian = true, IsVegan = true, IsGlutenFree = true, ContainsNuts = false },
                        new Rice { Id = 2, Name = "Egg Fried", Description = "Fluffy rice stir-fried with soft scrambled egg, gently seasoned for a savoury, satisfying taste. Light, simple, and perfectly balanced to pair with any curry.", ImageUrl = "images/rice/eggFried.png", Price = 3.50m, IsVegetarian = true, IsVegan = false, IsGlutenFree = true , ContainsNuts = false },
                        new Rice { Id = 3, Name = "Keema", Description = "Fragrant basmati rice cooked with spiced minced meat, onions, and a blend of aromatic herbs and spices. Rich, savory, and subtly spiced, it’s hearty and full of flavour.", ImageUrl = "images/rice/keema.png", Price = 5.00m, IsVegetarian = false, IsVegan = false, IsGlutenFree = true, ContainsNuts = false }
                    );

                    context.Naans.AddRange(
                        new Naan { Id = 1, Name = "Gluten Free", Description = "Soft, chewy flatbread made without gluten, lightly brushed with butter, offering a delicate, tender texture that pairs perfectly with any curry.", ImageUrl = "images/naan/glutenFree.png", Price = 3.50m, IsVegetarian = true, IsVegan = false, IsGlutenFree = true, ContainsNuts = false },
                        new Naan { Id = 2, Name = "Peshwari", Description = "Soft, pillowy flatbread filled with a sweet, nutty mixture of coconut, almonds, and raisins. Lightly brushed with butter for a rich, fragrant finish.", ImageUrl = "images/naan/peshwari.png", Price = 4.50m, IsVegetarian = true, IsVegan = false, IsGlutenFree = false, ContainsNuts = true },
                        new Naan { Id = 3, Name = "Cheese", Description = "Soft, fluffy flatbread stuffed with melted cheese, baked to golden perfection, and lightly brushed with butter for a rich, indulgent taste.", ImageUrl = "images/naan/cheese.png", Price = 4.00m, IsVegetarian = true, IsVegan = false, IsGlutenFree = false, ContainsNuts = false }
                    );

                    context.SaveChanges();
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.MapBlazorHub();
            app.MapFallbackToPage("/_Host");

            app.Run();
        }
    }
}
