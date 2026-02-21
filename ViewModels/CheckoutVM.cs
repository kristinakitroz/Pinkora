namespace Pinkora.ViewModels
{
    public class CheckoutVM
    {
        public string? ShippingAddress { get; set; }
        public string? Phone { get; set; }
        public string PaymentMethod { get; set; } = "Cash"; // Cash / Card

        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
