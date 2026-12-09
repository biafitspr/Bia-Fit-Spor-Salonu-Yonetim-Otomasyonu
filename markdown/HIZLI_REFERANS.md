# ⚡ HIZLI REFERANS KARTI

**Print veya yan panele yapıştır!**

---

## 🔄 MIGRATION ÇALIŞMA AKIŞI

```
1️⃣ HAZIRLIK
   └─ Terminal: mysqldump -u root -h localhost biafit_db > backup.sql

2️⃣ MIGRATION (SQL)
   └─ File: VeritabaniMigration_AntrenorUye_Fixed.sql
   └─ Çalıştır: phpMyAdmin veya MySQL CLI

3️⃣ DOĞRULAMA
   └─ File: VeritabaniMigration_Dogrulama.sql
   └─ Kontrol: PRE → POST queries

4️⃣ KOD TESTI
   └─ File: MIGRATION_SONRASI_KOD_KONTROL_REHBERI.md
   └─ Test: AtaAsync, AktifAntrenorIdAsync, vb.

5️⃣ TEMİZLİK (Opsiyonel)
   └─ SQL: DROP TABLE AntrenorUye_Old;
```

---

## 🗂️ DOSYALAR (Hangi Dosya Ne İçin?)

| Dosya | Oku | Çalıştır | Zaman |
|-------|-----|----------|-------|
| **MIGRATION_BASLANGIÇ.md** | ✅ FIRST | ❌ | 5 dk |
| **VERITABANI_MIGRATION_FINAL_RAPOR.md** | ✅ SECOND | ❌ | 10 dk |
| **VeritabaniMigration_AntrenorUye_Fixed.sql** | ✅ Review | ✅ SQL RUN | 2 dk |
| **VeritabaniMigration_Dogrulama.sql** | ✅ Review | ✅ SQL RUN | 5 dk |
| **MIGRATION_SONRASI_KOD_KONTROL_REHBERI.md** | ✅ Review | ✅ C# Test | 10 dk |

---

## ✅ TABLo YENİ ŞEMASI

```
AntrenorUye
├── Id ← NEW PK (AUTO_INCREMENT)
├── AntrenorId ← Foreign Key
├── UyeId ← Foreign Key (WAS PK)
├── AktifMi ← NEW (DEFAULT TRUE)
├── AtanmaTarihi ← (Renamed: AtamaTarihi → AtanmaTarihi)
├── SonlandirmaTarihi ← NEW (NULL)
│
├── UNIQUE (UyeId, AktifMi) ← NEW CONSTRAINT
├── FK (AntrenorId) → Kullanicilar(Id)
├── FK (UyeId) → Kullanicilar(Id)
│
└── INDEX:
	├── idx_uye_aktif (UyeId, AktifMi)
	├── idx_antrenor (AntrenorId)
	├── idx_antrenor_aktif (AntrenorId, AktifMi)
	└── idx_tarihler (AtanmaTarihi, SonlandirmaTarihi)
```

---

## 🎯 UNIQUE KEY KURALÜ

```
UNIQUE (UyeId, AktifMi) = ?

IF AktifMi = TRUE
  THEN Max 1 satır per UyeId
  ELSE Sınırsız satır per UyeId
```

| UyeId | AntrenorId | AktifMi | Status |
|-------|-----------|--------|--------|
| 15 | 17 | 1 | ✅ |
| 15 | 20 | 1 | ❌ HATA |
| 15 | 17 | 0 | ✅ |
| 15 | 20 | 0 | ✅ |

---

## 💿 BACKUP / GERI YÜKLEME

**Backup Al (Terminal):**
```bash
mysqldump -u root -h localhost biafit_db > backup.sql
```

**Geri Yükle (Hata Durumu):**
```bash
mysql -u root -h localhost biafit_db < backup.sql
```

**VEYA SQL'de:**
```sql
DROP TABLE AntrenorUye;
RENAME TABLE AntrenorUye_Old TO AntrenorUye;
```

---

## 🧪 HIZLI TEST SORGUSU

```sql
-- Mevcut Atamalar
SELECT AntrenorId, UyeId FROM AntrenorUye WHERE AktifMi=TRUE;
-- Beklenen: 2 satır (17,15) ve (2,23)

-- UNIQUE KEY Test (HATA vermeli)
INSERT INTO AntrenorUye (AntrenorId, UyeId, AktifMi) VALUES (18,15,TRUE);
-- ❌ Error: Duplicate entry

-- Geçmiş Test (Başarı)
INSERT INTO AntrenorUye (AntrenorId, UyeId, AktifMi) VALUES (17,15,FALSE);
-- ✅ Query OK

-- Tüm İstatistik
SELECT COUNT(*) AS 'Aktif', SUM(CASE WHEN AktifMi=FALSE THEN 1 ELSE 0 END) AS 'Pasif'
FROM AntrenorUye;
```

---

## 📍 KONTROL NOKTASI

```
[ ] Backup alındı mı?
[ ] Migration başarısız da test edildi mi?
[ ] Mevcut 2 kayıt korundu mu?
[ ] UNIQUE KEY çalışıyor mu?
[ ] FK'ler oluşturuldu mu?
[ ] C# kodu çalışıyor mu?
[ ] Yeni atama yapılabildi mi?
[ ] Eski tablo silinebilir mi?
```

---

## ⚠️ HATA ÇÖZÜPLÜ

| Hata | Çözüm |
|------|-------|
| `Duplicate entry for key 'uk_uye_aktif'` | Zaten aktif atama var. Deaktif et sonra atama yap. |
| `Cannot delete: foreign key constraint` | Atamaları sil sonra üyeyi sil. |
| `Table doesn't exist` | Backup'tan geri yükle veya AntrenorUye_Old'dan rename et. |
| `Syntax error` | SQL dosyasını dikkatle kontrol et. |

---

## 🎯 KRITIK HATIRLA

```
❌ DELETE kullanma
✅ UPDATE AktifMi=FALSE + SonlandirmaTarihi=NOW()

❌ Eski UNIQUE(AntrenorId,UyeId)
✅ Yeni UNIQUE(UyeId,AktifMi)

❌ SELECT ... WHERE UyeId=?
✅ SELECT ... WHERE UyeId=? AND AktifMi=TRUE

❌ INSERT ... ON DUPLICATE KEY UPDATE
✅ UPDATE ... + INSERT (BEGIN TRANSACTION)
```

---

## 📞 İHNİYAÇ DURUMUNDA

1. **Tüm dosyaları oku:** VERITABANI_ANALIZ_DETAYLI.md
2. **Backup'tan geri yükle:** mysqldump komut
3. **Sorgu kontrol et:** SQL sorguyu editörde çalıştır
4. **Hata mesajını oku:** MySQL error code kontrol et

---

**Hazır mısın? LET'S GO! 🚀**

