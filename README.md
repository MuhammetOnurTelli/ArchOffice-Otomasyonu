# ArchOffice - Mimarlık Ofisi Otomasyonu

ArchOffice, bir mimarlık ofisinde proje, görev, teklif ve ödeme süreçlerini tek yerden yönetmek için geliştirilen bir Windows masaüstü uygulamasıdır. Görsel Programlama II dersi kapsamında hazırlanmıştır.

## Özellikler

### Yönetici
- Ofis özeti ekranı: aktif proje, geciken görev, kalan tahsilat, bekleyen talep
- Kullanıcı yönetimi (aktif / pasif yapma)
- Proje onaylama, reddetme ve mimar atama
- Ödeme kaydı, ödeme vadeleri ve vade hatırlatması
- Revizyon talepleri ve grafikli genel raporlar
- Ofis ayarları: ofis adı ve logo (PDF tekliflerde kullanılır)
- Veritabanı ve dosyaların yedeğini alma

### Mimar
- Kendisine atanan projeleri görme
- Proje aşamaları ve görev takibi, görev hatırlatması
- Malzeme bazlı teklif / metraj hazırlama ve PDF çıktısı alma
- Proje dosyaları (çizim, PDF, fotoğraf) ekleme ve sürüm takibi
- Revizyon taleplerini görme ve tamamlama

### Müşteri
- Üye olma ve proje talebi oluşturma
- Proje aşamalarını ve ödemeleri takip etme
- Revizyon talebi gönderme

### Genel
- Giriş ekranından şifre değiştirme
- Proje listelerinde tüm sütunlarda arama
- Koyu temalı arayüz

## Kullanılan Teknolojiler
- C# Windows Forms, .NET Framework 4.8
- SQLite (System.Data.SQLite.Core 1.0.119)
- PDFsharp-GDI 6.2.4

## Güvenlik
- Şifreler SHA256 ile özetlenerek saklanır.
- Kullanıcı girdileri SQL sorgularına parametre olarak aktarılır.

## Kurulum
1. Depoyu indirin veya klonlayın.
2. `ArchOffice.slnx` dosyasını Visual Studio ile açın.
3. NuGet paketlerinin geri yüklenmesini bekleyin.
4. `F5` ile çalıştırın. Veritabanı (`archoffice.db`) ilk açılışta otomatik oluşturulur.

## Deneme Hesapları

| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Yönetici | admin | admin123 |
| Mimar | mimar1 | mimar123 |
| Mimar | selim | selim123 |

Müşteri hesabı giriş ekranındaki üye olma bölümünden oluşturulur. Şifreler giriş ekranındaki şifre değiştirme butonuyla değiştirilebilir.

## Proje Yapısı
- `ArchOffice/Formlar` : Uygulama ekranları
- `ArchOffice/Siniflar` : Veritabanı, şifreleme, tema, PDF ve dosya işlemleri