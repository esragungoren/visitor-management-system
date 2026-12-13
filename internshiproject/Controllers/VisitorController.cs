using internshiproject.Data;
using internshiproject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;
using System.Security.Principal;



namespace internshiproject.Controllers
{
    [Authorize]
    public class VisitorController : Controller //tarayıcıdan gelen istekleri (request) karşılayıp bir sayfa (View) döndürmekle görevlidir.
    {
        private readonly ApplicationDbContext _db;
        //_db bir anahtar. Bu anahtar, veritabanının kapısını açıyor. Sadece "böyle bir anahtarım olacak" diye ilan ediyoruz, henüz eline almadık. Veritabanına bağlanmak için kullanılan nesne burada tutulur. readonly demek, bu değişkenin sadece constructor içinde atanabileceği, sonradan değiştirilemeyeceği anlamına gelir.
        public VisitorController(ApplicationDbContext db)
        {
            _db = db;  //Biri bana dışarıdan bir db (veritabanı bağlantısı) versin, ben de onu kendi anahtarım olan _db'ye koyayım
        }              //parametredeki db'yi, kalıcı hafızaya (_db) kopyala
       
        
        public IActionResult Index()
        {
            //Anahtarımızı (_db) kullanarak veritabanındaki Visitor tablosunun içindeki tüm satırları çekip visitor adında bir listeye koyuyoruz. Yani şu an visitor değişkeni, veritabanındaki tüm ziyaretçileri içeren bir liste.
            var visitor = _db.Visitor.Where(v => v.IsCheckedOut == false).ToList(); //Visitor tablosundaki tüm kayıtları değil, sadece out alanı false olanları getir
            return View("Index", visitor); //Kullanıcıya Index.cshtml adlı sayfada visitor listesini gösteriyoruz.
        }





        [HttpPost] //Tarayıcı sadece bir formu gönderirken bu metoda gelir, sayfayı açarken (GET) gelmez
        [ValidateAntiForgeryToken]
        //Parantez içine bir şey yazmamızın sebebi, bu metodun çalışabilmesi için dışarıdan bir malzemeye (veriye) ihtiyaç duymasıdır.
        public IActionResult Create(Visitor visitor) //önce onun ne tür bir şey (Tip) olduğunu, sonra da ona ne isim vereceğini yazıyor.
        {                                          
            // Veritabanına (Any ile) sor: "Bu TC'ye sahip VE IsCheckedOut durumu false olan biri var mı?"
            if (_db.Visitor.Any(v => v.TcNo == visitor.TcNo && v.IsCheckedOut == false))
            {
                // Varsa, Hata Kayıt Defterine not düş! (İlk tırnak içi boş kalırsa genel hata mesajı olarak üstte çıkar, ikincisi ekranda çıkacak mesajdır)
                ModelState.AddModelError("", "Bu TC kimlik numarasına sahip ziyaretçi zaten şu an içeride bulunuyor!");
            }

            if(!string.IsNullOrEmpty(visitor.TcNo) && visitor.TcNo.Any(char.IsLetter))
            {
                ModelState.AddModelError("TcNo", "Lütfen sadece rakam giriniz!");
            }

            if (!string.IsNullOrEmpty(visitor.NameSurname) && visitor.NameSurname.Any(char.IsDigit))
            {
                ModelState.AddModelError("NameSurname", "Lütfen ad soyad alanına rakam girmeyiniz!");
            }

            // KONTROL: Bu TC daha önce sisteme girmiş mi? Girdiyse ismi eşleşiyor mu?
            var existingRecord = _db.Visitor.FirstOrDefault(v => v.TcNo == visitor.TcNo);
            if (existingRecord != null && existingRecord.NameSurname != visitor.NameSurname)
            {
                ModelState.AddModelError("", $"Bu TC Kimlik Numarası sistemde '{existingRecord.NameSurname}' adına kayıtlıdır.");
            }

            if (ModelState.IsValid) //Eğer üstteki kurallardan bir tanesi bile ihlal edilmişse (yani torbaya tek bir tane bile hata mesajı atılmışsa), IsValid sonucu false döner.
            {
                visitor.IsCheckedOut = false;
                _db.Visitor.Add(visitor); //Add() veriyi henüz veritabanına yazmıyor, sadece "bunu ekleyeceğim" diye bellekte işaretliyor
                var yeniLog = new ActionLog
                {
                    UserName = User.Identity?.Name ?? "Bilinmeyen Kullanıcı", //? "eğer solundaki şey boşsa (null), hataya düşme, direkt boş dön." Yani User.Identity boşsa, .Name'e erişmeye çalışıp patlamak yerine, sonucu null yapar.
                    ActionType = "CREATE",                                   //?? "eğer solundaki şey null ise, sağdaki değeri kullan." Yani User.Identity?.Name null çıkarsa, "Bilinmeyen Kullanıcı" yazsın.
                    Details = $"{visitor.TcNo} TC kimlik numaralı {visitor.NameSurname} adlı ziyaretçinin kaydı oluşturuldu.",
                    ActionDate = DateTime.Now
                };
                _db.ActionLogs.Add(yeniLog);
                _db.SaveChanges();
                TempData["Basarili"] = "Ziyaretçi sisteme başarıyla kaydedildi!";
            }

            else
            {
                // Hataları TempData ile taşı ki Index sayfasında görünsün
                var hatalar = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["Hata"] = string.Join(" | ", hatalar);
                //ModelState.Values = 3 kutu (TcNo kutusu, Isim kutusu, Yas kutusu)
                //SelectMany(v => v.Errors) = "her kutuyu (v) aç, içindeki kağıtları (v.Errors) al, hepsini tek torbaya dök
            }

                return RedirectToAction("Index"); //işlem bitince kullanıcıyı tekrar liste sayfasına yönlendiriyor, böylece güncel listeyi görür.
            //yeni ziyaretçiyi veritabanına ekliyor. Add sadece hafızada işaretliyor, gerçek kaydı SaveChanges() yapıyor
        }





        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid Id) // (TÜR İSİM)
        {
            var visitor = _db.Visitor.Find(Id); //veritabanına gidip, id'si eşleşen ziyaretçiyi bul ve getir. yeni bir kutu açıyorum, adı visitor, içine de veritabanından gelen sonucu koy
            if (visitor != null)
            {
                if (visitor.IsCheckedOut == true)
                {
                    // Eğer adam zaten çıkmışsa, işlemi anında durdur ve hata fırlat!
                    TempData["Hata"] = "Sistem Uyarısı: Bu ziyaretçinin çıkış işlemi daha önceden yapılmış!";
                    return RedirectToAction("Index");
                }

                visitor.IsCheckedOut = true;
                visitor.ExitTime = DateTime.Now;

                var yeniLog = new ActionLog
                {
                    UserName = User.Identity?.Name ?? "Bilinmeyen Kullanıcı",
                    ActionType = "DELETE",
                    Details = $"{visitor.TcNo} TC kimlik numaralı {visitor.NameSurname} adlı ziyaretçinin kaydı silindi.",
                    ActionDate = DateTime.Now
                };

                _db.ActionLogs.Add(yeniLog);
                _db.SaveChanges();
                TempData["Basarili"] = "Ziyaretçi çıkışı başarıyla yapıldı!";
            }
            else
            {
                // ID bulunamazsa hacker testini (IDOR) burada savuşturuyoruz
                TempData["Hata"] = "Sistem Hatası: Geçersiz ziyaretçi kaydı!";
            }


            return RedirectToAction("Index");

            //Burda her işlem için yeni bir public oluşturuyoruz. Eğer ki bu işlem yeni bir htmlcss e yönlendirseydi view(..) yapıp yeni bir view oluştururduk.
        }





        public IActionResult Edit(Guid Id) //Görevi sadece veritabanından eski bilgileri alıp formun içini doldurarak ekranı açmaktır.
        {
            var visitor = _db.Visitor.Find(Id);
            if (visitor == null)
            {
                return NotFound();
            }
            return View(visitor);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Visitor visitor)
        {//Görevi, ekranda değiştirilmiş olan o yeni bilgileri alıp hızla mutfağa (veritabanına) gidip eskisinin üstüne yazmaktır.

            if (!string.IsNullOrEmpty(visitor.TcNo) && visitor.TcNo.Any(char.IsLetter))
            {
                ModelState.AddModelError("TcNo", "Lütfen sadece rakam giriniz!");
            }

            if (_db.Visitor.Any(v => v.TcNo == visitor.TcNo && v.IsCheckedOut == false && v.Id != visitor.Id))
            {
                // Varsa, Hata Kayıt Defterine not düş! (İlk tırnak içi boş kalır, ikincisi ekranda çıkacak mesajdır)
                ModelState.AddModelError("", "Bu TC kimlik numarasına sahip ziyaretçi zaten şu an içeride bulunuyor!");
            }

            if (!string.IsNullOrEmpty(visitor.NameSurname) && visitor.NameSurname.Any(char.IsDigit))
            {
                ModelState.AddModelError("NameSurname", "Lütfen ad soyad alanına rakam girmeyiniz!");
            }

            // KONTROL: Bu TC daha önce sisteme girmiş mi? Girdiyse ismi eşleşiyor mu? AMA ŞU AN DÜZENLEDİĞİMİZ KİŞİYİ (Id) GÖRMEZDEN GEL!
            var existingRecord = _db.Visitor.FirstOrDefault(v => v.TcNo == visitor.TcNo && v.Id != visitor.Id);
            if (existingRecord != null && existingRecord.NameSurname != visitor.NameSurname)
            {
                ModelState.AddModelError("", $"Bu TC Kimlik Numarası sistemde '{existingRecord.NameSurname}' adına kayıtlıdır. Farklı bir isim girilemez!");
            }


            if (ModelState.IsValid)
            {//Önce veritabanından ziyaretçinin orijinal (eski) halini buluyoruz
                var orijinalZiyaretci = _db.Visitor.Find(visitor.Id);

                if (orijinalZiyaretci != null)
                {
                    // 2. Sadece ekrandan gelen form bilgilerini güncelliyoruz
                    orijinalZiyaretci.TcNo = visitor.TcNo;
                    orijinalZiyaretci.NameSurname = visitor.NameSurname;
                    orijinalZiyaretci.PurposeVisit = visitor.PurposeVisit;

                    // DİKKAT: EntryTime, IsCheckedOut veya ExitTime alanlarına DOKUNMUYORUZ!
                    // Böylece veritabanındaki ilk giriş saati aynen korunmuş oluyor.

                    // 3. Değişiklikleri kaydet (Update yazmamıza gerek yok, Entity Framework orijinal veride değişiklik yaptığımızı otomatik algılar)

                    // --- KARA KUTUYA LOG YAZMA İŞLEMİ ---
                    var yeniLog = new ActionLog
                    {
                        UserName = User.Identity?.Name ?? "Bilinmeyen Kullanıcı",
                        ActionType = "UPDATE",
                        Details = $"{visitor.TcNo} TC kimlik numaralı {visitor.NameSurname} adlı ziyaretçinin kaydı güncellendi.",
                        ActionDate = DateTime.Now
                    };

                    _db.ActionLogs.Add(yeniLog);
                    _db.SaveChanges();
              
              
                    // Ama koda _db.Visitor.Update(visitor) dediğimde: Formda EntryTime kutusu olmadığı için veri boş gelir. C# boş kalan bu alana otomatik olarak "şu anki saati" yazar. Update() metodu da ayırt etmeksizin bütün sütunları veritabanında güncellediği için ilk giriş saatin silinip yerine düzenleme yaptığın saat yazılmış olur.
                    TempData["Basarili"] = "Ziyaretçi bilgileri başarıyla güncellendi!";
                    return RedirectToAction("Index");
                }
                else
                {
                    // HACKER KALKANI: Post edilen ID veritabanında yoksa!
                    TempData["Hata"] = "Sistem Hatası: Güncellenmek istenen kayıt bulunamadı veya değiştirilmiş!";
                    return RedirectToAction("Index");
                }

            }

            return View(visitor);
        }




        public IActionResult History(string aramaMetni)
        {
            // Visitor tablosundaki HERKESİ getir ama henüz çalıştırılmamış hali.
            var query = _db.Visitor.AsQueryable();
            //AsQueryable(), "bu tablo üzerinde adım adım filtre ekleyebileceğim bir sorgu nesnesi oluştur" demek. Filtre yani.

            // 2. Kullanıcı arama kutusuna bir şey yazmış mı kontrol ediyoruz
            if (!string.IsNullOrEmpty(aramaMetni))
            {
                // 3. Yazdıysa, TC No VEYA İsim içinde bu metin geçiyor mu diye query ismi ile filtreliyoruz
                query = query.Where(v => v.TcNo.Contains(aramaMetni) || v.NameSurname.Contains(aramaMetni));
            }

            // 4. Sadece filtreden geçen (veya arama yoksa tüm) kayıtları veritabanından çekip listeliyoruz
            var visitors = query.OrderByDescending(v => v.EntryTime).ToList();

            return View(visitors);
        }



    }

}
//[ActionName("Create")] etiketi olmasa, form Create diye seslenir ama kimse cevap vermez (çünkü metodun gerçek adı CreatePOST), hata alırsın.
//Eğer bu sayfanın içinde bir form olsaydı ve kullanıcı bir butona basıp sana veri gönderseydi (örneğin yeni bir ziyaretçi kaydetme), o veriyi karşılayacak olan metoda zorunlu olarak [HttpPost] yazman gerekirdi.
//Arka Plandaki Döngü: _db.Visitor.Where(...) kodu, veritabanındaki Visitor tablosunda satır satır gezer. Tıpkı bir foreach döngüsü gibi tüm kayıtları tek tek eline alır.
// v harfi, döngünün o an üzerinde işlem yaptığı tek bir satırı (yani o anki ziyaretçi kaydını) temsil eder. Visitor kelimesinin baş harfi olduğu için standart olarak v seçilmiştir. Oraya x, y, ziyaretci veya ahmet yazsan da kod çalışır; ancak sektör standardı, temsil ettiği modelin (tablonun) baş harfini küçük harfle kullanmaktır (Örn: User için u, Product için p).
//Nasıl Okunmalı?: v => v.IsCheckedOut == false ifadesini şu şekilde okumalısın: "Bana öyle bir v (ziyaretçi) ver ki, bu ziyaretçinin IsCheckedOut özelliği false olsun."



//var ogrenci = new Ogrenci();             var ogrenci = new Ogrenci
//ogrenci.Isim = "Ahmet";                  {   Isim = "Ahmet",           aynıdır. Ogrenci kalıptır. ogrenci değişkeni ise o kalıbın bir örneğidir.
//ogrenci.Yas = 20;                            Yas = 20    }             İsim ve Yas alanları, Ogrenci kalıbının (class) içinde tanımlanmış özelliklerdir. Bu özellikler, ogrenci değişkeninin sahip olduğu verilerdir.


//Edit(Guid Id) → parametre olarak sadece bir kimlik numarası (Guid) alıyor.
//İkinci Edit(Visitor visitor) → parametre olarak tüm ziyaretçi nesnesini (formdan gelen verilerle doldurulmuş) alıyor.