[KARGO-OTOMASYONU-README.md](https://github.com/user-attachments/files/36676553/KARGO-OTOMASYONU-README.md)
# Kargo Otomasyonu (kargootomasyonu1)

SQL Server üzerindeki **KargoDB** veritabanı ile çalışan, **Windows Forms** ile geliştirilmiş masaüstü kargo otomasyonu. Uygulama; şube, müşteri, kurye, kargo, durum ve hareket kayıtlarının yönetimi için ekranlar, işlem loglarının izlenmesi için salt okunur bir panel ve hazır rapor sorguları içerir.

---

## İçindekiler

- [Özellikler](#özellikler)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Gereksinimler](#gereksinimler)
- [Veritabanı Bağlantısı](#veritabanı-bağlantısı)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Proje Yapısı](#proje-yapısı)
- [Ekranlar](#ekranlar)
- [Veritabanı Şeması](#veritabanı-şeması)
- [Uygulama Akışı ve Mimari](#uygulama-akışı-ve-mimari)
- [Notlar](#notlar)

---

## Özellikler

- **Giriş / bağlantı ekranı:** "BAĞLAN" butonu SQL Server bağlantısını test eder ve ana menüyü açar.
- **Ana menü:** Tüm modüllere tek ekrandan erişim.
- **Tablo yönetim ekranları (CRUD):** Kargo, kurye, müşteri, şube, kargo durumu ve kargo hareketleri için ekleme, güncelleme, silme ve listeleme.
- **İlişkili açılır listeler:** Kargo ekranında gönderici/alıcı müşteri, çıkış/varış şubesi, kurye ve durum; hareket ekranında kargo, şube ve durum listeleri ilgili tablolardan doldurulur.
- **Tablodan forma aktarma:** DataGridView'de bir satıra tıklanınca ilgili kayıt form alanlarına yüklenir.
- **İşlem logları:** Trigger'ların `Sistem_Log` tablosuna yazdığı denetim kayıtları salt okunur olarak, en yeni kayıt üstte olacak şekilde listelenir.
- **Tutarlı arayüz:** Her form için ayrı pastel renk paleti (pudra pembesi, lila, sakura, şeftali, gül kuvars, mint), Segoe UI fontları ve özelleştirilmiş DataGridView görünümü.
- **İkonlar:** `ikonlar` klasöründeki PNG dosyaları çalışma anında butonlara yerleştirilir.
- **Tip edilmiş veri kümesi:** `KargoDBDataSet.xsd` ile 7 tablo ve 16 stored procedure sorgusu için TableAdapter tanımları.

---

## Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Dil | C# |
| Çatı | .NET Framework 4.7.2 |
| Arayüz | Windows Forms (WinForms) |
| Veri erişimi | ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`) |
| Veritabanı | Microsoft SQL Server / KargoDB |
| Tip edilmiş veri | `KargoDBDataSet.xsd` + TableAdapter'lar |
| Çözüm biçimi | `.slnx` (Visual Studio 2022+) |
| NuGet | System.Memory 4.6.3, System.Buffers 4.6.1, System.Numerics.Vectors 4.6.1, System.Runtime.CompilerServices.Unsafe 6.1.2, System.Diagnostics.DiagnosticSource 11.0.1 |

---

## Gereksinimler

- Windows işletim sistemi
- Visual Studio 2022 veya üzeri (`.slnx` çözüm dosyasını destekleyen sürüm)
- .NET Framework 4.7.2 geliştirici paketi
- Yerel SQL Server örneği
- **KargoDB** veritabanı (tablolar, stored procedure'ler ve trigger'lar ile)
- Windows Kimlik Doğrulaması ile SQL Server'a erişim yetkisi

---

## Veritabanı Bağlantısı

Bağlantı dizesi `kargootomasyonu1\App.config` içinde tanımlıdır:

```xml
<connectionStrings>
  <add name="KargoDBConnectionString"
       connectionString="Data Source=.;Initial Catalog=KargoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

- `Data Source=.` → bilgisayardaki varsayılan SQL Server örneği.
- `Initial Catalog=KargoDB` → hedef veritabanı.
- `Integrated Security=True` → Windows kimlik doğrulaması.
- Farklı bir sunucu kullanılıyorsa yalnızca `Data Source` değerini değiştirmek yeterlidir.

Formların tamamı bağlantı dizesini `ConfigurationManager.ConnectionStrings["KargoDBConnectionString"]` üzerinden okur.

---

## Kurulum ve Çalıştırma

1. KargoDB veritabanının yerel SQL Server örneğinde mevcut olduğundan emin olun.
2. `kargootomasyonu1.slnx` dosyasını Visual Studio ile açın.
3. NuGet paketlerini geri yükleyin (solution açılırken otomatik yapılır).
4. `F5` ile derleyip çalıştırın.
5. Açılan giriş ekranında **BAĞLAN** butonuna tıklayın; bağlantı başarılıysa ana menü açılır.

---

## Proje Yapısı

```
kargootomasyonu1/
├── kargootomasyonu1.slnx              # Visual Studio çözüm dosyası
└── kargootomasyonu1/
    ├── App.config                     # KargoDB bağlantı dizesi
    ├── Program.cs                     # Uygulama giriş noktası (Form1)
    ├── Form1.cs                       # Giriş / bağlantı ekranı
    ├── Form2.cs                       # Ana menü
    ├── kargolar.cs                    # Kargo CRUD
    ├── kuryeler.cs                    # Kurye CRUD
    ├── musteriler.cs                  # Müşteri CRUD
    ├── subeler.cs                     # Şube CRUD
    ├── KargoDurumlari.cs              # Boş durum formu şablonu
    ├── KargoDurumlari1.cs             # Kargo durumu CRUD
    ├── kargoHareketleri.cs            # Kargo hareketi CRUD
    ├── islemLoglari.cs                # Sistem logu (salt okunur)
    ├── KargoDBDataSet.xsd / .xsc / .xss
    │                                  # Tip edilmiş veri kümesi tanımı
    ├── KargoDBDataSet.Designer.cs     # Üretilen DataSet + TableAdapter kodları
    ├── packages.config                # NuGet paket listesi
    ├── ikonlar/                       # Arayüzde kullanılan PNG ikonlar
    └── Properties/                    # AssemblyInfo, Resources, Settings
```

Her form için ayrıca Visual Studio tarafından üretilen `.Designer.cs` ve `.resx` dosyaları bulunur.

---

## Ekranlar

| Form | Dosya | Görev |
|---|---|---|
| Giriş ekranı | `Form1.cs` | Bağlantıyı test eder, ana menüyü açar ve kendini gizler. |
| Ana menü | `Form2.cs` | Şubeler, Müşteriler, Kargo Durumları, Kuryeler, Kargolar, Kargo Hareketleri ve İşlem Logları ekranlarını açar; "Geri Dön" ile giriş ekranına döner. Buton ikonları çalışma anında yüklenir. |
| Kargolar | `kargolar.cs` | Kargo ekleme/güncelleme/silme/listeleme. Açılır listeler Musteriler, Subeler, Kuryeler ve KargoDurumlari tablolarından doldurulur. |
| Kuryeler | `kuryeler.cs` | Kurye ekleme/güncelleme/silme/listeleme; şube seçimi ve aktiflik durumu. |
| Müşteriler | `musteriler.cs` | Müşteri ekleme/güncelleme/silme/listeleme. İlişkili kargo kayıtları varsa silme engellenir ve kullanıcı bilgilendirilir. |
| Şubeler | `subeler.cs` | Şube ekleme/güncelleme/silme/listeleme. Bağlı kargo/kurye kayıtları varsa silme engellenir. |
| Kargo Durumları | `KargoDurumlari1.cs` | Durum tanımı ekleme/güncelleme/silme/listeleme. |
| Kargo Hareketleri | `kargoHareketleri.cs` | Hareket ekleme/güncelleme/silme/listeleme; kargo, şube ve durum seçimi. |
| İşlem Logları | `islemLoglari.cs` | `Sistem_Log` kayıtlarını salt okunur listeler (`ORDER BY 1 DESC`). |

> `KargoDurumlari.cs` boş bir form şablonudur; menüden `KargoDurumlari1` açılır.

---

## Veritabanı Şeması

### Tablolar

| Tablo | Sütunlar |
|---|---|
| **Subeler** | `SubeID` (PK, identity), `SubeAdi`, `Sehir`, `Ilce`, `Telefon`, `Adres` |
| **Musteriler** | `MusteriID` (PK, identity), `AdSoyad`, `Telefon`, `Email`, `Sehir`, `Adres` |
| **Kuryeler** | `KuryeID` (PK, identity), `AdSoyad`, `Telefon`, `Plaka`, `SubeID` (FK → Subeler), `AktifMi` |
| **KargoDurumlari** | `DurumID` (PK, identity), `DurumAdi`, `Aciklama` |
| **Kargolar** | `KargoID` (PK, identity), `TakipNo`, `GondericiID` (FK → Musteriler), `AliciID` (FK → Musteriler), `CikisSubeID` (FK → Subeler), `VarisSubeID` (FK → Subeler), `KuryeID` (FK → Kuryeler), `DurumID` (FK → KargoDurumlari), `AgirlikKg`, `Ucret`, `GonderimTarihi`, `TahminiTeslimTarihi` |
| **KargoHareketleri** | `HareketID` (PK, identity), `KargoID` (FK → Kargolar), `SubeID` (FK → Subeler), `DurumID` (FK → KargoDurumlari), `IslemTarihi`, `Aciklama` |
| **Sistem_Log** | `LogID` (PK, identity), `TabloAdi`, `KayitID`, `IslemTuru`, `Aciklama`, `IslemTarihi` |

### İlişkiler (Foreign Key)

- `Kargolar` → `Musteriler` (gönderici ve alıcı), `Subeler` (çıkış ve varış), `Kuryeler`, `KargoDurumlari`
- `KargoHareketleri` → `Kargolar`, `Subeler`, `KargoDurumlari`
- `Kuryeler` → `Subeler`

### İndeksler

- Benzersiz: `Kargolar.TakipNo`, `Subeler.SubeAdi`, `KargoDurumlari.DurumAdi`
- Performans: `Kargolar` (DurumID, GonderimTarihi, TakipNo), `KargoHareketleri` (KargoID, SubeID, DurumID, IslemTarihi), `Kuryeler` (AdSoyad, Telefon), `Musteriler` (AdSoyad, Sehir, Telefon), `Subeler` (Sehir, Ilce, SubeAdi)

### Stored Procedure'ler (22)

| Grup | Prosedürler |
|---|---|
| **Listeleme** | `sp_TumKargolariGetir`, `sp_TumKuryeleriGetir`, `sp_TumMusterileriGetir`, `sp_TumSubeleriGetir`, `sp_TumDurumlariGetir`, `sp_TumHareketleriGetir` |
| **Filtreleme** | `sp_DurumaGoreKargo`, `sp_KargoyaGoreHareket`, `sp_SehreGoreMusteri`, `sp_SehreGoreSube`, `sp_SubeyeGoreKurye` |
| **Güncelleme / ekleme** | `sp_DurumEkle`, `sp_DurumAciklamaGuncelle`, `sp_HareketAciklamaGuncelle`, `sp_KargoUcretGuncelle`, `sp_KuryeDurumGuncelle`, `sp_MusteriAdresGuncelle`, `sp_SubeTelefonGuncelle` |
| **Raporlar** | `sp_Rapor_SubeCiroVeYogunluk`, `sp_Rapor_KuryePerformans`, `sp_Rapor_MusteriGonderiOzeti`, `sp_Rapor_HareketIslemAnalizi` |

### Trigger'lar (18)

`Kargolar`, `Kuryeler`, `Musteriler`, `Subeler`, `KargoDurumlari` ve `KargoHareketleri` tablolarının her birinde **AFTER INSERT**, **AFTER UPDATE** ve **AFTER DELETE** olmak üzere üçer trigger bulunur (ör. `trg_Kargo_Insert`, `trg_Kargo_Update`, `trg_Kargo_Delete`). Trigger'lar yapılan değişiklikleri `Sistem_Log` tablosuna yazar; uygulamadaki İşlem Logları ekranı bu kayıtları gösterir.

---

## Uygulama Akışı ve Mimari

1. `Program.Main` uygulamayı `Form1` ile başlatır.
2. `Form1`, `App.config`'ten bağlantı dizesini okur; BAĞLAN butonu bağlantıyı açar, `Form2` ana menüsünü gösterir.
3. Ana menüdeki her buton ilgili formu `ShowDialog()` ile açar.
4. Formlar veriyi `SqlDataAdapter` ile çekip `DataGridView`'e bağlar; ekleme/güncelleme/silme işlemleri parametreli `SqlCommand` cümleleriyle yürütülür.
5. Veritabanı trigger'ları her değişikliği `Sistem_Log`'a kaydettiği için İşlem Logları ekranı otomatik olarak denetim izi oluşturur.

---

## Notlar

- Bağlantı dizesi yalnızca `App.config` içinde tutulur.
- Formların görsel ayarları (renkler, fontlar, buton stilleri) çoğunlukla `Load` olayında kod ile uygulanır.
- `KargoDBDataSet.xsd` içinde 7 tablo ve 16 stored procedure sorgusu için TableAdapter tanımı bulunur.
- Veritabanında geliştirme sırasında girilmiş örnek kayıtlar mevcuttur.
