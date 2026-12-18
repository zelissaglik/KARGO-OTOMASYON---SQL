USE KargoDB;
GO


CREATE OR ALTER  PROCEDURE sp_TumKargolariGetir
AS
BEGIN
    SELECT * FROM Kargolar;
END;
GO


CREATE OR ALTER PROCEDURE sp_DurumaGoreKargo
    @DurumID INT
AS
BEGIN
    SELECT * FROM Kargolar
    WHERE DurumID = @DurumID;
END;
GO


CREATE OR ALTER  PROCEDURE sp_KargoUcretGuncelle
    @KargoID INT,
    @YeniUcret DECIMAL(10,2)
AS
BEGIN
    UPDATE Kargolar
    SET Ucret = @YeniUcret
    WHERE KargoID = @KargoID;
END;
GO

EXEC sp_TumKargolariGetir;
EXEC sp_DurumaGoreKargo @DurumID = 2;
EXEC sp_KargoUcretGuncelle @KargoID=4, @YeniUcret=160.00;



