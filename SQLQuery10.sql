CREATE or alter TRIGGER trg_Musteri_Insert
ON Musteriler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Musteriler', MusteriID, 'INSERT', CONCAT('Yeni müşteri: ', AdSoyad, ' (', Sehir, ')')
    FROM inserted;
END;
GO

CREATE or alter TRIGGER trg_Musteri_Update
ON Musteriler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Musteriler', i.MusteriID, 'UPDATE', CONCAT(i.AdSoyad, ' | Eski Tel: ', d.Telefon, ' -> Yeni Tel: ', i.Telefon)
    FROM inserted i
    INNER JOIN deleted d ON i.MusteriID = d.MusteriID;
END;
GO

CREATE or alter TRIGGER trg_Musteri_Delete
ON Musteriler
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Musteriler', MusteriID, 'DELETE', CONCAT('Müşteri silindi: ', AdSoyad)
    FROM deleted;
END;
GO