# Kütüphane Yönetim Sistemi — Test Planı

## Hazırlık
- `library.db` yoksa uygulama ilk açılışta otomatik oluşturur
- Test hesapları: `ahmet@example.com / user123`, `admin / admin123`

---

## MODÜL 1 — Kimlik Doğrulama

### TC-01 — Kullanıcı Girişi (Başarılı)
1. Uygulamayı aç → Rol Seçim ekranı görünür
2. "Kullanıcı" kartına tıkla
3. E-posta: `ahmet@example.com` / Şifre: `user123`
4. "Giriş Yap" tıkla
- **Beklenen:** Kullanıcı Dashboard açılır, sol üstte "Kütüphane", alt kısımda "Ahmet Yılmaz" görünür

### TC-02 — Kullanıcı Girişi (Hatalı Şifre)
1. E-posta: `ahmet@example.com` / Şifre: `yanlis`
2. "Giriş Yap" tıkla
- **Beklenen:** Kırmızı hata mesajı görünür, dashboard açılmaz

### TC-03 — Admin Girişi
1. "Yönetici" kartına tıkla
2. Kullanıcı adı: `admin` / Şifre: `admin123`
- **Beklenen:** Admin Dashboard açılır, "Aktif Kiralamalar" sekmesi aktif

### TC-04 — Admin Hatalı Giriş
1. Şifre yanlış gir
- **Beklenen:** Hata mesajı, erişim yok

### TC-05 — Yeni Kullanıcı Kaydı
1. Kullanıcı Girişi ekranından "Kayıt Ol" linkine tıkla
2. Ad: `Test`, Soyad: `Kullanıcı`, E-posta: `test@ornek.com`, Şifre: `test123`, Tekrar: `test123`
3. "Kayıt Ol" tıkla
- **Beklenen:** Direkt kullanıcı dashboarda giriş yapılır

### TC-06 — Kayıt Validasyonları
| Durum | Beklenen Hata |
|-------|--------------|
| Ad/Soyad boş | "Ad ve soyad zorunludur." |
| E-posta `@` yok | "Geçerli bir e-posta..." |
| E-posta `user@` (domain yok) | "Geçerli bir e-posta..." |
| Şifre 5 karakter | "en az 6 karakter" |
| Şifreler eşleşmiyor | "Şifreler eşleşmiyor." |
| Var olan e-posta | "Bu e-posta adresi zaten kayıtlı." |

### TC-07 — Geri Dön Butonu
1. Herhangi giriş ekranında "Geri Dön" tıkla
- **Beklenen:** Rol Seçim ekranına döner

---

## MODÜL 2 — Kullanıcı Paneli: Kitaplar

### TC-08 — Kitap Listesi Yüklenir
1. Giriş yap → Books sekmesi
- **Beklenen:** 25 kitap listelenir (sayfa: "25 kitap listeleniyor")

### TC-09 — Gerçek Zamanlı Arama
1. Arama kutusuna "orhan" yaz
- **Beklenen:** "Benim Adım Kırmızı", "Kar", "Masumiyet Müzesi" görünür, diğerleri kaybolur
2. Kutuyu temizle
- **Beklenen:** Tüm 25 kitap tekrar görünür

### TC-10 — Büyük/Küçük Harf Duyarsız Arama
1. "KAFKA" yaz
- **Beklenen:** "Dönüşüm" görünür
2. "kafka" yaz
- **Beklenen:** Aynı sonuç

### TC-11 — Yazar Adıyla Arama
1. "dostoyevski" yaz
- **Beklenen:** "Suç ve Ceza", "Karamazov Kardeşler" görünür

### TC-12 — Kategori Filtresi
1. Kategori dropdown'dan "Bilim Kurgu" seç
- **Beklenen:** Sadece "Vakıf" ve "Dune" görünür
2. Aynı anda "dune" yaz
- **Beklenen:** Sadece "Dune" görünür
3. Kategoriyi temizle (ComboBox'tan seçimi kaldır)
- **Beklenen:** Tüm kitaplar geri döner

### TC-13 — Boş Arama Sonucu
1. "zzzzzz" yaz
- **Beklenen:** "Sonuç bulunamadı" ekranı + büyük arama ikonu görünür

### TC-14 — Kitap Detay Paneli
1. Listeden "1984" seçmek için tıkla
- **Beklenen:** Alt panelde: "1984 · George Orwell · Dünya Klasikleri · 328 sayfa · 21 gün kiralama · Can, 1949 · Raf: C-2" görünür

### TC-15 — Kitap Kiralama
1. Müsait bir kitap seç (AvailableCopies > 0)
2. "Kirala" butonuna tıkla
- **Beklenen:** Yeşil başarı mesajı, kitabın müsait kopya sayısı 1 azalır

### TC-16 — Kiralanmış Kitap Kiralamaya Çalışma
1. Müsait kopyası 0 olan bir kitap seçmeye çalış
- **Beklenen:** O kitap listede görünmez (GetAvailableBooksAsync filtreli)

### TC-17 — Kiralama Limiti (Max 3)
1. 3 farklı kitabı kirala
2. 4. kitabı kiralamaya çalış
- **Beklenen:** "En fazla 3 kitap aynı anda kiralanabilir." hatası

---

## MODÜL 3 — Kullanıcı Paneli: Kiralamalarım

### TC-18 — Kiralama Listesi
1. Sol menüden "Kiralamalarım" sekmesi
- **Beklenen:** Kiralanan kitap(lar) görünür, "Aktif" badge'i yeşil

### TC-19 — İade Talebi Gönderme
1. Listeden aktif bir kiralama seç
2. "İade Talep Et" butonuna tıkla
- **Beklenen:** Başarı mesajı → durum "İade Bekliyor" (turuncu badge)

### TC-20 — İade Bekleyen Kiralamaya Tekrar Talep Gönderme
1. "İade Bekliyor" durumundaki kiralama seç
2. "İade Talep Et" butonu kontrol et
- **Beklenen:** Buton pasif (canExecute yalnızca Active ve Overdue kabul eder)

### TC-21 — Sidebar Kiralama Sayısı Badge
1. Aktif kiralamalar varken sol menüdeki "Kiralamalarım" butonuna bak
- **Beklenen:** Kırmızı sayı badge'i aktif kiralama sayısını gösterir

### TC-22 — Gecikme Borç Uyarısı
- **Not:** Bu testi gerçekleştirmek için DB'de süresi geçmiş kiralama oluşturmak gerekir
- Borç > 0 ise kırmızı uyarı bandı header'da görünmeli

---

## MODÜL 4 — Kullanıcı Paneli: Şifre Değiştir

### TC-23 — Başarılı Şifre Değişimi
1. "Şifre Değiştir" sekmesi
2. Mevcut: `user123` / Yeni: `yeniSifre1` / Tekrar: `yeniSifre1`
3. "Şifreyi Güncelle" tıkla
- **Beklened:** Yeşil başarı mesajı
4. Çıkış yap, yeni şifreyle giriş yap → başarılı

### TC-24 — Yanlış Mevcut Şifre
1. Mevcut şifre yanlış gir
- **Beklenen:** "Mevcut şifre hatalı." mesajı

### TC-25 — Şifre Eşleşmiyor
1. Yeni şifre ve tekrar farklı gir
- **Beklened:** "Yeni şifreler eşleşmiyor." mesajı

### TC-26 — Kısa Şifre
1. Yeni şifre 5 karakter gir
- **Beklenen:** "Yeni şifre en az 6 karakter..." mesajı

---

## MODÜL 5 — Admin Paneli: Kiralamalar

### TC-27 — Aktif Kiralamalar Listesi
1. Admin girişi → "Aktif Kiralamalar" sekmesi
- **Beklenen:** Tüm Active ve Overdue durumdaki kiralamalar listelenir

### TC-28 — Gecikmiş Kiralama Rengi
- Süresi geçmiş kiralamalar turuncu/sarı arka planla vurgulanmış olmalı

### TC-29 — İade Talepleri Görüntüleme
1. "İade Talepleri" sekmesi
- **Beklened:** TC-19'da oluşturulan talep burada görünür

### TC-30 — İade Onaylama
1. Listeden bir talebi seç
2. Alt panelde kitap adı ve gecikme ücreti görünmeli
3. "İadeyi Onayla" tıkla
- **Beklenen:** Başarı mesajı, talep listeden kalkar, kitap müsait olur

---

## MODÜL 6 — Admin Paneli: Envanter

### TC-31 — Envanter Listesi
1. "Envanter" sekmesi
- **Beklenen:** 25 kitap, her biri toplam/müsait/kiralık kopya sayılarıyla listelenir

### TC-32 — Kitap Detay (Envanter)
1. Listeden bir kitap seç
- **Beklenen:** Alt panelde başlık, yazar, kategori, sayfa, raf, yayınevi, yıl görünür

### TC-33 — Kiralamayı Kapatma
1. Envanterde bir kitap seç → "Aç/Kapat" tıkla
- **Beklenen:** Başarı mesajı; kitap italik ve soluk görünür; "KİRALAMA" sütununda "Kapalı"
2. Kullanıcı panelinde bu kitabı ara
- **Beklened:** Listede görünmez

### TC-34 — Kiralamayı Tekrar Açma
1. Kapalı kitabı seç → "Aç/Kapat" tıkla
- **Beklenen:** "kiralamaya açıldı" mesajı; kullanıcı listesinde tekrar görünür

### TC-35 — Kitap Kaldırma
1. Envanterde bir kitap seç → "Kaldır" tıkla
- **Beklenen:** Kitap envanterde kaybolur (soft delete)

### TC-36 — Kitap Düzenleme
1. Kitap seç → "Düzenle" tıkla
2. Başlık değiştir → "Kaydet"
- **Beklenen:** Overlay kapanır; envanterde yeni başlık görünür

---

## MODÜL 7 — Admin Paneli: Kitap Ekle

### TC-37 — Başarılı Kitap Ekleme
1. "Kitap Ekle" sekmesi
2. Kitap Adı: "Test Kitap", ISBN: "1234567890", Sayfa: 200
3. Yazar: listeden seç, Kategori: seç, Raf: seç, Kopya: 2
4. "Kitabı Kaydet" tıkla
- **Beklenen:** Yeşil başarı mesajı, form sıfırlanır

### TC-38 — Zorunlu Alan Kontrolü
1. Kitap adı boş bırak → kaydet
- **Beklenen:** Hata mesajı

### TC-39 — Yeni Yazar Ekleme
1. Yazar alanının yanındaki "Yeni" butonuna tıkla
2. Ad: "Yeni", Soyad: "Yazar" → "Yazarı Kaydet"
- **Beklened:** Yazar dropdown'a eklenir ve otomatik seçilir

### TC-40 — Yeni Kitap Kullanıcıda Görünür
1. TC-37'yi tamamla
2. Kullanıcı panelinde "Test Kitap" ara
- **Beklened:** Kitap görünür

---

## MODÜL 8 — Admin Paneli: Üyeler

### TC-41 — Üye Listesi
1. "Üyeler" sekmesi
- **Beklenen:** 3 seed üye + TC-05'te kayıt olanlar listelenir; "Aktif" badge yeşil

### TC-42 — Üye Kiralama Geçmişi
1. Listeden Ahmet Yılmaz'ı seç
- **Beklened:** Alt panelde kiralama geçmişi görünür

### TC-43 — Üye Pasifleştirme
1. Bir üye seç → "Pasifleştir" tıkla
- **Beklened:** Başarı mesajı; satır italik+soluk; "Pasif" kırmızı badge
2. O hesapla giriş yapmayı dene
- **Beklened:** "E-posta veya şifre hatalı." (IsActive=false)

### TC-44 — Üye Aktifleştirme
1. Pasif üye seç → "Aktifleştir" tıkla
- **Beklened:** Üye tekrar aktif, giriş yapabilir

---

## MODÜL 9 — Admin Paneli: Özet

### TC-45 — İstatistik Kartları
1. "Özet" sekmesi
- **Beklened:** 4 kart görünür:
  - Toplam Kitap: 25 (silme yapılmadıysa)
  - Aktif Kiralama: mevcut aktif sayısı
  - Gecikmiş: 0 (yeni kurulumda)
  - Toplam Üye: mevcut üye sayısı

---

## MODÜL 10 — İş Kuralları Doğrulama

### TC-46 — Kiralama Süresi Hesabı
| Sayfa | Beklenen Süre |
|-------|--------------|
| "Dönüşüm" (96 sayfa) | 7 gün |
| "Küçük Prens" (96 sayfa) | 7 gün |
| "1984" (328 sayfa) | 21 gün |
| "Dune" (896 sayfa) | 30 gün |

### TC-47 — Otomatik Gecikmiş Tespiti
- Uygulama her açılışta süresi geçmiş Active kiralamalar Overdue'ya işaretlenir
- Admin → Aktif Kiralamalar'da bu kiralamalar vurgulanmalı

### TC-48 — Çıkış / Logout
1. Her dashboard'da "Çıkış Yap" tıkla
- **Beklened:** Rol seçim ekranına döner

### TC-49 — Navigasyon Tutarlılığı
1. Kullanıcı panelinde sekme değiştir → header başlığı güncellenir
2. Admin panelinde sekme değiştir → header başlığı güncellenir

---

## Hızlı Smoke Test (5 dakika)

```
1. Aç → Rol seçim görünür                          ✓/_
2. Kullanıcı girişi (ahmet@example.com / user123)   ✓/_
3. 25 kitap görünür                                 ✓/_
4. "orhan" ara → 3 kitap                           ✓/_
5. Kategori filtre → 1 kategori seç                ✓/_
6. Kitap seç → alt detay paneli açılır             ✓/_
7. Kirala → başarı mesajı                          ✓/_
8. Kiralamalarım sekmesi → kiralama görünür        ✓/_
9. İade talep et                                   ✓/_
10. Çıkış → Admin girişi (admin / admin123)        ✓/_
11. İade Talepleri → onayla                        ✓/_
12. Kitap Ekle → bir kitap ekle                    ✓/_
13. Üyeler → pasifleştir/aktifleştir               ✓/_
14. Özet → kartlar görünür                         ✓/_
```
