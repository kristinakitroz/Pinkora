namespace Pinkora.ViewModels
{
    //ViewModel e klasa so se koristi samo za prikazuvanje na podatoci vo View
    public class CartItemVM
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImagePath { get; set; }
    }
}
