namespace internshiproject.Models;
using System.ComponentModel.DataAnnotations;

public class Visitor
{
    public Guid Id { get; set; } //Tahmin edilmesi imkansız şifreler verilir ki istenilidği zaman diğer id'lere gidilmesin web sitesindeyken.

    [Required(ErrorMessage = "TC Kimlık No zorunludur.")] //Bu alan kesinlikle boş (null) kalamaz.
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik numarası tam 11 haneli olmalıdır!")]
    public string TcNo { get; set; }

    [Required(ErrorMessage = "Ad Soyad alanı boş bırakılamaz.")]
    [StringLength(50, ErrorMessage ="Bu alan en fazla 50 karakter olabilir.")]
    public string NameSurname { get; set; }

    [Required(ErrorMessage = "Ziyaret amacı belirtilmelidir.")]
    [StringLength(100, ErrorMessage ="Bu alan en fazla 100 karakter olabilir.")]
    public string PurposeVisit { get; set; }
    public bool IsCheckedOut { get; set; } = false;
    public DateTime EntryTime { get; set; } = DateTime.Now;
    public DateTime? ExitTime { get; set; } //Soru işareti kullanıcı orayı boş bırakırsa hata olmasın diye boş bırakılabilir demektir. 
}

//M (Models) Verinin işlemleri, Visitor.cs senin veritabanındaki "Ziyaretçi" tablonun C# dilindeki birebir kopyasıdır.
//V (Views) Kullanıcının gördüğü HTML sayfalarıdır.
//C (Controllers) İşin beyni, Gelen istekleri alır, karar verir ve yönlendirir.

//Models klasörü tabloların karşılığıdır. Klasörün içine entity classlar konur. Sadece verinin tanım yeridir.