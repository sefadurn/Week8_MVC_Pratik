var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();  // MVC uygulama özelliklerini etkinleþtirmek ve hem view'leri hem de controller'larý kullanabilmek için gerekli servisleri ekledik.

var app = builder.Build();
app.UseStaticFiles(); //  Burayý yazmassan eðer, wwwroot içerisinde dosyalar tarayýcýya gönderilmez.


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=home}/{action=MainPage}"

    );


app.Run();


/*  KAVRAMLAR

CONTROLLER : Kullanýcýdan gelen istekleri iþler, uygun model ile etkiliþime geçer ve gerekli View'a ileterek kullancýya yanýt saðlar.

ACTÝON : Controller içerisindeki metot.

MODEL : Uygulamanýn veri yapýlarý ve iþ mantýðýný temsil eder. Genellikle veritabaný ile etkileþimde bulunur ve veriyi iþler. 

VÝEW : Kullanýcý arayüzünü temsil eder ve kullanýcýya veri sunar.

RAZOR: C# kodunu HTML içinde kolayca yazabilmeni saðlar.Özel iþaretleme sözdizimi kullanýr --> @

RAZORVÝEW : MVC mimarisinde Controller’dan dönen verileri kullanýcýya göstermek için kullanýlýr.

WWWROOT : Web uygulamanýn istemciye (tarayýcýya) direkt olarak sunacaðý statik dosyalarýn tutulduðu yerdir.

BUÝLDER.BUÝLD() : Builder içindeki ayarlarla birlikte bir WebApplication nesnesi üretir.
                  Yani uygulamanýn çalýþtýrýlabilir halini oluþturur.

APP.RUN() : ASP.NET Core uygulamalarýnda programýn çalýþmaya baþlamasýný ve HTTP isteklerini   baþlamasýný saðlayan metottur. EÐer olmazsa uygulama calýsmaz cünkü request- response döngüsünü baþlatmaz.





 */