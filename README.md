# OOP-Park-Simulasyonu
C# ve OOP prensipleri kullanılan <img width="757" height="535" alt="Ekran Alıntısı3" src="https://github.com/user-attachments/assets/737f042c-1214-4b0a-80e6-25276fddd0b9" />
<img width="755" height="531" alt="Ekran Alıntısı2" src="https://github.com/user-attachments/assets/9728ddd1-f0ca-4686-ae87-ca24e34df7cc" />
<img width="758" height="530" alt="Ekran Alıntısı" src="https://github.com/user-attachments/assets/884e4c31-fe68-4cf5-9b3b-5dfe109c665a" />
NESNE YÖNELİMLİ PROGRAMLAMA (OOP) DÖNEM PROJESİ
Proje Adı: Profesyonel Araç Park Etme Simülasyonu ve Tekil Kurulum Mimarisi
Geliştirici Ortamı: C# (.NET 8.0) & Windows Forms

1. Projenin Amacı ve Genel Mimarisi
Bu proje, Nesne Yönelimli Programlama (OOP) prensiplerinin gerçek dünya fizik simülasyonlarına nasıl entegre edilebileceğini göstermek amacıyla geliştirilmiştir. Projede, kullanıcıların dinamik engellerle ve daralan park alanlarıyla mücadele ettiği, zaman ve yakıt kısıtlamalarına sahip çok seviyeli (Level System) bir simülasyon tasarlanmıştır.

2. Nesne Yönelimli Programlama Prensiplerinin Uygulanışı
A. Kalıtım (Inheritance)
Projenin fizik motorunun temelini Arac isimli soyut bir üst sınıf (base class) oluşturmaktadır. Araçların ortak özellikleri (X, Y koordinatları, Hız, Dönüş Açısı, Yakıt vb.) bu sınıfta tanımlanmıştır.
Otomobil ve Tir sınıfları bu base class'tan miras (inherit) alarak türetilmiştir. Böylece kod tekrarı önlenmiş ve merkezi bir fizik kontrolü sağlanmıştır.

B. Çok Biçimlilik (Polymorphism)
Türetilen sınıflar, üst sınıftaki sanal (virtual) metotları kendi fiziksel özelliklerine göre ezmiştir (override).

Örnek: Arac sınıfındaki GazVer() ve SagaDon() metotları, Otomobil sınıfında hızlı ivmelenme ve keskin dönüş yapacak şekilde çalışırken; Tir sınıfında ağır ivmelenme ve kısıtlı manevra yapacak şekilde çok biçimli olarak yeniden yazılmıştır.

C. Kapsülleme (Encapsulation)
Araçların durum verileri (Örn: Yakit, MaksimumHiz) dışarıdan doğrudan değiştirilmeye karşı kapsüllenmiştir ({ get; protected set; }). Yakıt değeri sadece GazVer() metodu çağrıldığında sınıfın kendi içinden düşürülebilir, dışarıdan hileli bir şekilde manipüle edilemez.

D. Kompozisyon (Composition - 'Has-a' İlişkisi)
Projenin en karmaşık yapılarından biri olan ağır vasıta fiziği, kompozisyon ile çözülmüştür. Tir sınıfı, kendi içinde bağımsız bir Dorse nesnesi barındırır. Tır hareket ettiğinde, dorse nesnesi hesaplanan mafsal noktasından tırı takip eder ve gerçekçi bir makaslama/katlanma fiziği uygular.

3. Tekil Kurulum (Single-Install) ve Güvenlik Mekanizması
Proje isterleri doğrultusunda, oluşturulan Setup (Kurulum) paketinin aynı sisteme yalnızca bir kez kurulabilmesi garanti altına alınmıştır. Bu işlem için Inno Setup ve Windows Kayıt Defteri (Registry) kullanılmıştır.

Çalışma Mantığı: Setup dosyası çalıştırıldığı an InitializeSetup() metodu devreye girerek Registry üzerinde HKEY_CURRENT_USER\Software\OOPParkProje dizinini sorgular.

Eğer kurulum mührü bulunamazsa oyun sisteme kurulur ve işlem sonunda CurStepChanged yordamı ile Registry'ye silinmez bir kilit değeri yazılır.

Setup ikinci kez açıldığında, Registry'deki bu kilit tespit edilir, kurulum işlemi anında durdurulur ve kullanıcıya hata mesajı gösterilir.arak geliştirilmiş, tekil kurulum mekanizmalı tır/otomobil park simülasyonu.
