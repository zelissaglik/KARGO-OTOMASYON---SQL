CREATE  OR ALTER TRIGGER trg_Sube_Insert
ON Subeler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Subeler', SubeID, 'INSERT', CONCAT('Yeni şube eklendi: ', SubeAdi, ' (', Sehir, '/', Ilce, ')')
    FROM inserted;
END;
GO

CREATE OR ALTER TRIGGER trg_Sube_Update
ON Subeler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Subeler', i.SubeID, 'UPDATE', CONCAT(i.SubeAdi, ' | Eski Tel: ', d.Telefon, ' -> Yeni Tel: ', i.Telefon)
    FROM inserted i
    INNER JOIN deleted d ON i.SubeID = d.SubeID;
END;
GO

CREATE OR ALTER TRIGGER trg_Sube_Delete
ON Subeler
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Sistem_Log (TabloAdi, KayitID, IslemTuru, Aciklama)
    SELECT 'Subeler', SubeID, 'DELETE', CONCAT('Şube silindi: ', SubeAdi)
    FROM deleted;
END;
GO