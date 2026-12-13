using internshiproject.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);  //Ýnþaat baþlatýlýyor.
//Amacý, uygulamanýn nelere ihtiyacý varsa onlarý sisteme tanýtmaktýr.
// Add services to the container.
builder.Services.AddControllersWithViews(); //Sisteme diyorsun ki; "Ben bir MVC (Model-View-Controller) projesi yapýyorum. Hem arka plan kodlarým (Controller) olacak hem de kullanýcýnýn göreceði tasarýmlar (View) olacak. Lütfen bu özellikleri projeme dahil et.

builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        // Eðer bileti olmayan kaçak biri girmeye çalýþýrsa onu direkt Login'e fýrlat:
        options.LoginPath = "/Account/Login";
    });

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{//ApplicationDbContext adýnda bir veritabaný yöneticisi kullanacaðým, bunu yeteneklerinin arasýna ekle
    options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings:SQLConnection").Value);
}//Köprüyü çalýþtýrýrken veritabaný olarak SQL Server kullan ve hedef olarak da gidip appsettings.json dosyasýndan okuduðun o adrese baðlan
);

//sadece malzemeleri toplar ve uygulamanýn beynine "Sen bunlarý yapabilen bir yazýlýmsýn" dersin.

var app = builder.Build(); //Malzemeleri verdin ve binayý diktin. Artýk app isimli deðiþken uygulaman.

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) //Eðer þu an geliþtirme (Development) aþamasýnda DEÐÝLSEK, yani uygulama gerçek dünyadaysa hatalarý ziyaretçiye gösterme, onlarý /Home/Error isimli özel bir hata sayfasýna yönlendir. Kendi bilgisayarýndayken ise bu bloða hiç girmez, hatayý doðrudan senin yüzüne çarpar ki nerede yanlýþ yaptýðýný gör.
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//komutlarýn sýrasý önemlidir.
app.UseHttpsRedirection(); //Biri sitene güvensiz baðlantýyla (HTTP) gelirse, onu zorla güvenli (HTTPS) baðlantýya yönlendirir.
app.UseStaticFiles();//Resimlerin, CSS ve JavaScript dosyalarýnýn dýþarýdan okunabilmesine izin verir. Bunu silersen sitendeki hiçbir fotoðraf yüklenmez.
app.UseRouting(); //Adres çubuðuna yazýlan linklerin (örn: site.com/urunler) arka planda doðru koda gitmesi için rota sistemini açar.
app.UseAuthentication(); // ÖNCE KÝMLÝK KONTROLÜ
app.UseAuthorization(); //Bu adamýn buraya girmeye yetkisi var mý? kontrolünü aktif eder.

app.MapControllerRoute(
    name: "default",  //Birisi sitenin adresine dümdüz girdi (site.com yazýp enter'a bastý). Onu nereye yönlendirelim? Burada "Varsayýlan olarak onu Home (Anasayfa) kontrolcüsüne ve Index (Ana Görünüm) sayfasýna gönder" diyoruz.
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run(); //Ve dükkaný açtýk, motor çalýþýyor, site artýk istekleri kabul etmeye hazýr.




//Ben verinin tipini (string, int vs.) yazmýyorum. Sen eþittir (=) iþaretinin sað tarafýna bak, oradaki verinin ne olduðuna karar ver ve sol tarafýn tipini ona göre otomatik ayarla!
// List<Visitor> ziyaretciler = _db.Visitor.ToList();
// var ziyaretciler = _db.Visitor.ToList();
//C#, ToList() komutunu görünce bunun bir Liste olduðunu anlar ve tipi senin yerine arka planda ayarlar