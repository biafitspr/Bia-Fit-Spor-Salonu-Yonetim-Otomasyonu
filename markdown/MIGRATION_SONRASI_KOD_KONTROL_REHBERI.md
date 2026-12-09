# ⚙️ UYGULAMA KODU - MIGRATION SONRASI GEREKLİ UYARLAMALAR

**Status:** 📝 Tasarım Rehberi (Kod değişikliği gerekir mi?)

---

## 📋 KONTROL LISTESI

Aşağıdaki dosyaları **Migration SQL çalıştırıldıktan sonra** kontrol etmelisiniz:

### 1. **AtamaDeposu.cs** - KRITIK ⚠️

Bu dosya AntrenorUye tablosuna doğrudan yazarken ne yapıyor?

```csharp
public async Task<bool> AtaAsync(int antrenorId, int uyeId)
{
	// Hangi SQL kullanılıyor?
	// INSERT INTO AntrenorUye ... ?
	// INSERT ... ON DUPLICATE KEY UPDATE ... ? 
	// UPDATE + INSERT transaction ?

	// SORUN: Yeni şema ile meşru olması gerekiyor!
}
```

**Kontrol Edilecek Şeyler:**
- [ ] INSERT ... ON DUPLICATE KEY UPDATE var mı?
- [ ] Varsa, hangı UNIQUE KEY'e karşı?
- [ ] AktifMi UPDATE etiliyor mu?
- [ ] SonlandirmaTarihi SET ediliyor mu?
- [ ] Transaction kullanıyor mu?

**Beklenen Davranış (Yeni Şema):**

```sql
-- Mevcut Aktif atamayı Pasif Yap
UPDATE AntrenorUye 
SET AktifMi = FALSE, SonlandirmaTarihi = NOW()
WHERE UyeId = @UyeId AND AktifMi = TRUE;

-- Yeni Atamayı Ekle
INSERT INTO AntrenorUye (AntrenorId, UyeId, AktifMi)
VALUES (@AntrenorId, @UyeId, TRUE);
```

### 2. **RaporDeposu.cs** - GÖZETİ

Bu dosya "Hangi antrenör atanmış?" sorusunu nasıl soruyor?

```csharp
// Hangi SQL var?
SELECT ... FROM AntrenorUye ... ?

// KONTROL: AktifMi = TRUE koşulu var mı?
public async Task<int?> AktifAntrenorIdAsync(int uyeId)
{
	// SELECT AntrenorId FROM AntrenorUye WHERE UyeId=? AND AktifMi=TRUE
}
```

**Beklenen Davranış:**
```sql
SELECT AntrenorId FROM AntrenorUye 
WHERE UyeId = @UyeId AND AktifMi = TRUE
LIMIT 1;
```

### 3. **AtamaDeposu.cs** - Atama Kaldırma

Antrenör atama nasıl kaldırılıyor?

```csharp
public async Task<bool> AtamaKaldirAsync(int uyeId)
{
	// DELETE mı yoksa UPDATE AktifMi=FALSE mı?

	// BEKLENTİ: UPDATE AktifMi=FALSE, SonlandirmaTarihi=NOW()
}
```

**Beklenen Davranış:**
```sql
UPDATE AntrenorUye
SET AktifMi = FALSE, SonlandirmaTarihi = NOW()
WHERE UyeId = @UyeId AND AktifMi = TRUE;
```

### 4. **AtamaDeposu.cs** - İstatistikler

Trainer assignment count queries:

```csharp
public async Task<int> AntrenorUyeSayisiAsync(int antrenorId)
{
	// SELECT COUNT(*) ... WHERE AntrenorId = ? AND AktifMi = TRUE
}
```

**Beklenen Davranış:**
```sql
SELECT COUNT(*) FROM AntrenorUye 
WHERE AntrenorId = @AntrenorId AND AktifMi = TRUE;
```

---

## 🔧 YAPILACAK KOD DEĞİŞİKLİKLERİ

### Senaryo 1: Eğer Kod Zaten Doğruysa ✅

**Kontrol Komutları:**
```csharp
// 1. Migration SQL'i çalıştır
// 2. Bu kodu çalıştır:
var antrenorId = await atama.AktifAntrenorIdAsync(15);
// Sonuç: 17 (doğru)

var sayisi = await raporDep.AntrenorUyeSayisiAsync(17);
// Sonuç: 1 (doğru)

var tümü = await atama.UyeIdleriAsync(17, true); // AktifMi=TRUE
// Sonuç: [15, 23] (veya daha fazla)
```

**Yapılacak:** HIÇBIR ŞEY (Kod uyumlu!)

### Senaryo 2: Eğer Kod INSERT ... ON DUPLICATE KEY Kullanıyorsa ⚠️

**Eski Kod (Sorunlu):**
```csharp
// INSERT ... ON DUPLICATE KEY UPDATE
INSERT INTO AntrenorUye (AntrenorId, UyeId, AktifMi) 
VALUES (@AntrenorId, @UyeId, TRUE)
ON DUPLICATE KEY UPDATE AntrenorId = VALUES(AntrenorId);
// SORUN: Eski UNIQUE(AntrenorId,UyeId) ile çalışırken,
//        yeni UNIQUE(UyeId,AktifMi) ile sorun yaratır!
```

**Yeni Kod (Doğru):**
```csharp
// UPDATE + INSERT Pattern
BEGIN TRANSACTION;

// 1. Mevcut aktif atamayı Pasif Yap
UPDATE AntrenorUye 
SET AktifMi = FALSE, SonlandirmaTarihi = NOW()
WHERE UyeId = @UyeId AND AktifMi = TRUE;

// 2. Yeni atamayı ekle
INSERT INTO AntrenorUye (AntrenorId, UyeId, AktifMi)
VALUES (@AntrenorId, @UyeId, TRUE);

COMMIT;
```

### Senaryo 3: Eğer AktifMi Koşulu Kullanılmıyorsa ⚠️

**Eski Kod (Sorunlu):**
```sql
-- Hangi antrenör atanmış?
SELECT AntrenorId FROM AntrenorUye WHERE UyeId = @UyeId;
-- SORUN: Pasif kaydı da döndürür!
```

**Yeni Kod (Doğru):**
```sql
SELECT AntrenorId FROM AntrenorUye 
WHERE UyeId = @UyeId AND AktifMi = TRUE 
LIMIT 1;
```

---

## 📝 KOD KONTROLÜ VE AYARLAMA

### C# Kodu Kontrol Et:

**Dosya:** `BiaFit/Data/AtamaDeposu.cs`

Aşağıdaki metodları kontrol et:

```csharp
// 1. MUTLAKA KONTROL ET:
public async Task<bool> AtaAsync(int antrenorId, int uyeId)

// 2. MUTLAKA KONTROL ET:
public async Task<int?> AktifAntrenorIdAsync(int uyeId)

// 3. MUTLAKA KONTROL ET:
public async Task<bool> AtamaKaldirAsync(int uyeId)

// 4. MUTLAKA KONTROL ET:
public async Task<int> AntrenorUyeSayisiAsync(int antrenorId)

// 5. MUTLAKA KONTROL ET:
public async Task<List<int>> UyeIdleriAsync(int antrenorId, bool? aktif)
```

**Dosya:** `BiaFit/Data/RaporDeposu.cs`

Aşağıdaki metodları kontrol et:

```csharp
// 1. MUTLAKA KONTROL ET:
public async Task<DataTable> AntrenorUyeSayisiRaporuAsync()
		// SQL'de AktifMi=TRUE koşulu var mı?
```

---

## 🧪 TEST KOMUTLARI

Migration sonrasında bu C# komutlarını çalıştırarak uyumluluğu test edin:

### Test 1: Mevcut Atamalar

```csharp
// Atama deposu inject edilmiş olduğunu kabul ediyoruz
var atama = new AtamaDeposu(connection);

// Kontrol: UyeId 15 için Antrenör Kimdir?
var antrenorId = await atama.AktifAntrenorIdAsync(15);
Console.WriteLine($"Üye 15 antrenörü: {antrenorId}");
// Beklenen: 17

var antrenorId2 = await atama.AktifAntrenorIdAsync(23);
Console.WriteLine($"Üye 23 antrenörü: {antrenorId2}");
// Beklenen: 2
```

### Test 2: Antrenör Atama Sayısı

```csharp
// Kontrol: Antrenör 17'nin kaç aktif üyesi var?
int sayisi = await atama.AntrenorUyeSayisiAsync(17);
Console.WriteLine($"Antrenör 17'nin Aktif Üye Sayısı: {sayisi}");
// Beklenen: 1 (UyeId 15)

int sayisi2 = await atama.AntrenorUyeSayisiAsync(2);
Console.WriteLine($"Antrenör 2'nin Aktif Üye Sayısı: {sayisi2}");
// Beklenen: 1 (UyeId 23)
```

### Test 3: Yeni Atama

```csharp
// Test: Üye 15'i Antrenör 20'ye Ata
bool basarili = await atama.AtaAsync(20, 15);
Console.WriteLine($"Atama Sonucu: {basarili}");
// Beklenen: true

// Kontrol: Atama Değişti mi?
var yeniAntrenor = await atama.AktifAntrenorIdAsync(15);
Console.WriteLine($"Üye 15 Yeni Antrenörü: {yeniAntrenor}");
// Beklenen: 20

// Kontrol: Eski Atama Pasif mi?
// SELECT * FROM AntrenorUye WHERE UyeId=15 AND AktifMi=FALSE;
// Beklenen: AntrenorId=17 satırı mevcuttur
```

### Test 4: Geçmiş Kaydı Ekleme

```csharp
// SQL CLI'de kontrol:
// AntrenorId 17 ve UyeId 15 tekrar atama
INSERT INTO AntrenorUye (AntrenorId, UyeId, AktifMi, SonlandirmaTarihi)
VALUES (17, 15, FALSE, NOW());
// Beklenen: Başarıyla enters

SELECT * FROM AntrenorUye WHERE UyeId=15 ORDER BY AtanmaTarihi;
// Beklenen: 3 satır (2 talihsiz atama)
//   1. AntrenorId=17, AktifMi=1
//   2. AntrenorId=17, AktifMi=0 (Geçmiş)
//   3. AntrenorId=20, AktifMi=1
```

---

## 📋 ÖZET: KOD KONTROL LİSTESİ

- [ ] `AtamaDeposu.AtaAsync()` method reviewed (UPDATE+INSERT mi? Transaction mi?)
- [ ] `AtamaDeposu.AktifAntrenorIdAsync()` AktifMi=TRUE koşulu var mı?
- [ ] `AtamaDeposu.AtamaKaldirAsync()` DELETE yerine UPDATE AktifMi=FALSE mi?
- [ ] `RaporDeposu.AntrenorUyeSayisiRaporuAsync()` AktifMi=TRUE filtrelemesi mi?
- [ ] `KullaniciYonetimServisi.AntrenorAtaAsync()` çalışması kontrol edildi
- [ ] `KullaniciYonetimServisi.OtomatikAntrenorSecAsync()` çalışması kontrol edildi
- [ ] Tüm metodlar transaction içinde mi?
- [ ] Tüm SELECTs'te AktifMi koşulu mi varsa gerekiyor?

---

## 🎯 SONUÇ

**Gerekli İşler:**

1. ✅ Migration SQL'i çalıştır (VeritabaniMigration_AntrenorUye_Fixed.sql)
2. ✅ Doğrulama kontrolleri çalıştır (VeritabaniMigration_Dogrulama.sql)
3. 📝 C# Kodu kontrol et (AtamaDeposu, RaporDeposu)
4. 🧪 Test komutları çalıştır
5. ⚠️ Gerekirse kod düzeltmeleri yap

**Başarı Şartı:** Tüm test komutları beklenen sonuçları döndü.

---

**NOT:** Bu rehber, migration başarıyla çalıştırıldıktan sonra kullanılmalıdır. 💪

