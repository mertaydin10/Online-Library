using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApp1.Models
{
    public class KitapTuru
    {
        [Key] // Id alanı primary key olarak işaretlendi
        public int Id { get; set; }
        [Required(ErrorMessage ="Kitap Tür Adı Boş Kalamaz!")] // Ad alanı zorunlu olarak işaretlendi
        [MaxLength(25)] // Ad alanı için maksimum uzunluk sınırı belirlendi
        [DisplayName("Kitap Türü Adı")]
        public string Ad { get; set; }

    }
}
