using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace RestorantDB.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta formatı.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "TC Kimlik No zorunludur.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "TC No 11 haneli olmalıdır.")]
        public string TcNo { get; set; } = string.Empty;
        [Required(ErrorMessage = "İl seçimi zorunludur.")]
        public string DogumYeriIl { get; set; } = string.Empty;
        [Required(ErrorMessage = "İlçe seçimi zorunludur.")]
        public string DogumYeriIlce { get; set; } = string.Empty;
    }
}


