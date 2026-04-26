using System.ComponentModel.DataAnnotations;

namespace PracticeWork7
{
    public class ClothingItem
    {
        [Key]
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;

        // Властивість для зручного виводу в ListView
        public string DisplayName => $"{Brand} {Model} ({Color}, {Size})";
    }
}