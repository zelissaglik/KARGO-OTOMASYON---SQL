USE KargoDB;
GO


CREATE OR ALTER PROCEDURE sp_TumKuryeleriGetir
AS
BEGIN
    SELECT * FROM Kuryeler;
END;
GO


CREATE OR ALTER PROCEDURE sp_SubeyeGoreKurye
    @SubeID INT
AS
BEGIN
    SELECT * FROM Kuryeler
    WHERE SubeID = @SubeID;
END;
GO


CREATE OR ALTER PROCEDURE sp_KuryeDurumGuncelle
    @KuryeID INT,
    @AktifMi BIT
AS
BEGIN
    UPDATE Kuryeler
    SET AktifMi = @AktifMi
    WHERE KuryeID = @KuryeID;
END;
GO

EXEC sp_TumKuryeleriGetir;
EXEC sp_SubeyeGoreKurye @SubeID = 1;
EXEC sp_KuryeDurumGuncelle @KuryeID = 1, @AktifMi = 0;
