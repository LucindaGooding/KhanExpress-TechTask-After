using KhanExpress.SPA.Enums;

namespace KhanExpress.SPA.Entities
{
    public class Curry
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public bool IsVegetarian { get; set; }
        public bool IsVegan { get; set; }
        public bool IsGlutenFree { get; set; }
        public decimal Price { get; set; }
        public SpiceLevel SpiceLevel { get; set; }
    }
}
