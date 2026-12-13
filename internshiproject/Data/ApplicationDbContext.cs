using internshiproject.Models;
using Microsoft.EntityFrameworkCore;


namespace internshiproject.Data
{
    public class ApplicationDbContext : DbContext
    //iki nokta üst üste işareti, mirastır (Inheritance).Bu sınıf sıradan bir sınıf değil. NuGet'ten indirdiğim DbContext isimli ustanın tüm yeteneklerini miras alıyor. C# dilinden SQL diline çevirir.
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }
        //Veritabanı bağlantısının fiziksel olarak gerçekleştiği yer burasıdır.
        public DbSet<Visitor> Visitor { get; set; }
        //Veritabanı tablolarının oluştuğu yer burası. DbSet komutu C#'a "Veritabanında bana bir tablo oluştur" demektir. DbSet<Kalıp> Tabloİsmi

        public DbSet<ActionLog> ActionLogs { get; set; }
        public DbSet<User> Users { get; set; }
    }
}

//Models klasörüne gidip yeni bir C# sınıfı (Class) açarsın. İçerisine tablonun sütunlarını temsil edecek özellikleri (veri tiplerini) ve gerekli doğrulama kurallarını (Data Annotations) tanımlarsın.
//ApplicationDbContext.cs dosyasına gelirsin. Yeni modelin adını kullanarak, yeni bir DbSet<...> satırı eklersin. Bu işlem, altyapıya "Bu taslağı fiziksel bir veritabanı tablosu olarak kabul et" emrini verir.
//Paket Yöneticisi Konsolunu (Package Manager Console) açarsın. Add-Migration [Paketİsmi] komutunu çalıştırırsın. Bu komut, yazdığın C# kodları ile mevcut veritabanı arasındaki farkı analiz eder ve bu değişiklikleri yapacak bir "kurulum talimatı" (Migration dosyası) hazırlar.
//Yine aynı konsola Update-Database komutunu çalıştırırsın. Sistem hazırladığı o kurulum talimatını doğrudan SQL motoruna iletir ve senkronizasyon tamamlanır. Taslağın artık fiziksel bir tablodur.