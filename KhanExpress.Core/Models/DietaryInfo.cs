namespace KhanExpress.Core.Models;

public abstract class DietaryInfo
{
    public bool IsVegetarian { get; set; }
    public bool IsVegan { get; set; }
    public bool IsGlutenFree { get; set; }
    public bool ContainsNuts { get; set; }
}
