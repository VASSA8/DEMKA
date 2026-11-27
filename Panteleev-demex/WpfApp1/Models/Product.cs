using System.ComponentModel.DataAnnotations.Schema;

namespace WpfApp1.Models
{
    [Table("Tovar")]
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal? Price { get; set; }
        public string Supplier { get; set; }
        public string Manufacturer { get; set; }
        public string Category { get; set; }
        public int? Discount { get; set; }
        public int? StockQuantity { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }

        [NotMapped]
        public decimal FinalPrice => (Price ?? 0) * (1 - (decimal)(Discount ?? 0) / 100);

        [NotMapped]
        public string FullPhotoPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Photo))
                    return "pack://application:,,,/Images/picture.png";

                return $"pack://application:,,,/Images/{Photo.Trim()}";
            }
        }
    }
}