namespace KhanExpress.SPA.Entities
{
    public class Rice
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUlr { get; set; }
        public bool IsVegetarian { get; set; }
        public bool IsVegan { get; set; }
        public bool IsGlutenFree { get; set; }
        public decimal Price { get; set; }
    }
}
