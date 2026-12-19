CREATE or alter TRIGGER trg_Kurye_Insert
ON Kuryeler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Kuryeler', KuryeID, 'INSERT', CONCAT('Yeni kurye: ', AdSoyad, ', Plaka: ', Plaka)
    FROM inserted;
END;
GO

CREATE or alter TRIGGER trg_Kurye_Update
ON Kuryeler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Kuryeler', i.KuryeID, 'UPDATE', CONCAT(i.AdSoyad, ' | Plaka: ', d.Plaka, '->', i.Plaka, ' | AktifMi: ', d.AktifMi, '->', i.AktifMi)
    FROM inserted i
    INNER JOIN deleted d ON i.KuryeID = d.KuryeID;
END;
GO

CREATE or alter TRIGGER trg_Kurye_Delete
ON Kuryeler
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Kuryeler', KuryeID, 'DELETE', CONCAT('Kurye silindi: ', AdSoyad)
    FROM deleted;
END;
GO