namespace MarketSatisSistemi.Models
{
    public class Sale
    {
        public int Id { get; set; }

        // Hansı məhsul satılır? (Product ilə əlaqə qururuq)
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; } // Neçə ədəd satıldı?
        public decimal TotalPrice { get; set; } // Yekun Məbləğ (Məsələn: 2 ədəd * 5 AZN = 10 AZN)
        public DateTime SaleDate { get; set; } // Satışın edildiyi tarix və saat
    }
}