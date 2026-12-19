CREATE OR ALTER TRIGGER trg_Kargo_Insert
ON Kargolar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Kargolar', KargoID, 'INSERT', CONCAT('Yeni kargo eklendi. TakipNo: ', TakipNo, ', Ücret: ', Ucret, ' TL')
    FROM inserted;
END;
GO

CREATE OR ALTER TRIGGER trg_Kargo_Update
ON Kargolar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Kargolar', i.KargoID, 'UPDATE', CONCAT('TakipNo: ', i.TakipNo, ' | Eski DurumID: ', d.DurumID, ' -> Yeni DurumID: ', i.DurumID)
    FROM inserted i
    INNER JOIN deleted d ON i.KargoID = d.KargoID;
END;
GO

CREATE OR ALTER TRIGGER trg_Kargo_Delete
ON Kargolar
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Kargolar', KargoID, 'DELETE', CONCAT('Kargo kaydı silindi. TakipNo: ', TakipNo)
    FROM deleted;
END;
GO