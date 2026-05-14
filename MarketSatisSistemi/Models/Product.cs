namespace MarketSatisSistemi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateTime ExpirationDate { get; set; } // YENİ: Son İstifadə Tarixi
    }
}