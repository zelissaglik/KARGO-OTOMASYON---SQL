CREATE TRIGGER trg_KargoDurum_Insert
ON KargoDurumlari
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'KargoDurumlari', DurumID, 'INSERT', CONCAT('Yeni durum tanımlandı: ', DurumAdi)
    FROM inserted;
END;
GO

CREATE TRIGGER trg_KargoDurum_Update
ON KargoDurumlari
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'KargoDurumlari', i.DurumID, 'UPDATE', CONCAT('Eski Ad: ', d.DurumAdi, ' -> Yeni Ad: ', i.DurumAdi)
    FROM inserted i
    INNER JOIN deleted d ON i.DurumID = d.DurumID;
END;
GO

CREATE TRIGGER trg_KargoDurum_Delete
ON KargoDurumlari
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'KargoDurumlari', DurumID, 'DELETE', CONCAT('Kargo durumu silindi: ', DurumAdi)
    FROM deleted;
END;
GO