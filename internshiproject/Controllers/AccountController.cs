using internshiproject.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;



namespace internshiproject.Controllers
{
    public class AccountController : Controller
    {

        private readonly ApplicationDbContext _db;

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }



        [HttpGet] //Birisi sayfayı sadece görüntülemek istediğinde çalışan metottur. İçinde veri kaydetme, silme veya şifre kontrol etme işlemleri KESİNLİKLE yapılmaz. Sadece "Bana HTML sayfasını göster" talebidir
        public IActionResult Login() //Biri bu Login kapısını çalarsa, ona internet tarayıcısında açabileceği bir SONUÇ döndürecek
        {
            return View();
        }


    
    [HttpPost] //Artık sunucudan bir şey "istemiyorsun", sunucuya kendi yazdığın veriyi "fırlatıyorsun".
    //girilen bilgiler doğruysa, tarayıcıya "bu kişi giriş yaptı, onu hatırla" diyen gizli bir çerez (cookie) bırakıyor. Böylece kullanıcı başka sayfalara geçtiğinde, sistem her seferinde "sen kimsin" diye sormuyor, çerezden hatırlıyor.
        public async Task<IActionResult> Login(string username, string password)
        //Metot asenkron çalışıyor yani veritabanı işlemi gibi zaman alan işler beklenirken uygulamanın donmamasını sağlıyor. IActionResult ise "bir View döndür ya da başka bir sayfaya yönlendir" gibi farklı sonuç tiplerini temsil eden genel bir dönüş tipi.
        {
            // Veritabanında Kullanıcı Adı ve Şifresi Eşleşen Biri Var Mı?
            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null) // Kullanıcı Bulunduysa Giriş
            {
                // 4. AŞAMA: Çereze (Yaka Kartına) Gerçek Kullanıcı Adını Yazıyoruz
                var claims = new List<Claim> //kullanıcı hakkında bilgi taşıyan "claim" (iddia/bilgi parçası) listesi oluşturuluyor.
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("UserFullName", user.FullName) 
        };

                //"ClaimsIdentity" diye bir kalıp var, ondan new ile gerçek bir tane üretiyoruz, içine claims ve "CookieAuth" bilgilerini veriyoruz.
                var identity = new ClaimsIdentity(claims, "CookieAuth"); //Elindeki dağınık etiketleri (claims) alıp tek bir kimlik nesnesi haline getiriyor.
                var principal = new ClaimsPrincipal(identity);
                //şu an sistemde giriş yapmış olan kişi" derken hep ClaimsPrincipal tipinde bir nesne bekler. Yani identity'i, sistemin anlayacağı resmi kalıba sokuyoruz.

                await HttpContext.SignInAsync("CookieAuth", principal); //bu işlem biraz zaman alabilir (veri yazma/network işi), bitmesini bekle, ama bu arada sunucu başkasına da hizmet vermeye devam etsin
                //tarayıcıya gerçekten bir cookie gönderilir. O cookie'nin içinde (şifrelenmiş şekilde) yukarıda yazdığımız bilgiler var
                return RedirectToAction("Index", "Visitor");
            }
            else // Kullanıcı Bulunamadıysa (Hatalı Giriş)
            {
                ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı!";
                return View();
            }
        }



        [HttpPost] //Sisteme yeni bir veri göndermiyorsun (form doldurmuyorsun), sadece bir talepte bulunuyorsun. Bu yüzden [HttpPost] değil, [HttpGet]
        //Ama get ile oluşturmak sistem açığı olabilir bu yüzden post kullanıp sahte form oluşturmak daha mantıklıdır.
        public async Task<IActionResult> Logout()
        {
            // Sistemden çıkış yapıp çerezi temizle
            await HttpContext.SignOutAsync("CookieAuth"); //CookieAuth' etiketli giriş çerezini sil! Böylelikle yetkisiz olur.
            return RedirectToAction("Login", "Account"); //Account-Login sayfasına (Yani şifre girilen o ilk ana ekrana) yönlendiriyoruz ki, isterse şifreyle tekrar giriş yapabilsin.
        }

    } 
}



//Sistem açığı: sen bu siteye şifrenle giriş yaptın, arka planda başka bir siteye gidiyorsun ve o sitenin html kodlarına o sitede görünmeyecen ama olan resim kodu var.
//Chrome bu kodla resmi ekrana getirmek için o urlye otomatik get isteği atar. Ama o siteye istek atarken benim sitenin Cookie'lerini de otomatik isteğe ekler.
//Benim c# resimden gelen get isteğini alır, cookie'nin geçerli olduğunu görür ve çıkış yap butonuna bastığını zannederek seni kendi sisteminden atar.
//Ama post olursa boş form varmış gibi çıkış yapa basmadan atamaz seni.

//async : bu metodun içinde "zaman alan bir iş bekleyeceğim" demek, metodun başına yazılan bir işaret.
//await: "burada dur, bu işlem bitene kadar bekle, ama bu arada bilgisayar boşuna beklemesin, başka işlere baksın."
//Task < ...> : "bu metot şu an değil, ileride bir sonuç verecek" demek.Task < IActionResult > = "ileride bir IActionResult sonucu vereceğim."
//await olmasaydı, program kargo gelmeden "Kargo geldi!" yazardı (yanlış olurdu). await sayesinde gerçekten kargo gelene kadar bekliyor, ama bu arada program tamamen donmuyor, başka isteklere de cevap verebiliyor.