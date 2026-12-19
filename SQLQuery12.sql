CREATE or alter TRIGGER trg_KargoHareket_Insert
ON KargoHareketleri
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'KargoHareketleri', HareketID, 'INSERT', CONCAT('Yeni hareket eklendi. KargoID: ', KargoID, ', ŞubeID: ', SubeID, ', DurumID: ', DurumID)
    FROM inserted;
END;
GO

CREATE or alter  TRIGGER trg_KargoHareket_Update
ON KargoHareketleri
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'KargoHareketleri', i.HareketID, 'UPDATE', CONCAT('KargoID: ', i.KargoID, ' | Eski DurumID: ', d.DurumID, ' -> Yeni DurumID: ', i.DurumID)
    FROM inserted i
    INNER JOIN deleted d ON i.HareketID = d.HareketID;
END;
GO

CREATE or alter TRIGGER trg_KargoHareket_Delete
ON KargoHareketleri
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'KargoHareketleri', HareketID, 'DELETE', CONCAT('Hareket silindi. KargoID: ', KargoID)
    FROM deleted;
END;
GO