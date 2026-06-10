namespace InterceptorFilter.Models
{
    public record ProductViewModel(
        int Id, 
        string Name, 
        string Description, 
        decimal Price, 
        int StockQuantity);
}
