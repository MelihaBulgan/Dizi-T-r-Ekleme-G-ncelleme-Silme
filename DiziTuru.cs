using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ödevdiziekle.Models
{
    public class DiziTuru
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Dizi türü adı boş girilemez!")]
        [MaxLength(25)]
        [DisplayName("Dizi Türü Adı")]
        public string Name { get; set; }
    }
}
