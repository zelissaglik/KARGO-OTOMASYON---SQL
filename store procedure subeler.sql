USE KargoDB;
GO

CREATE PROCEDURE sp_TumSubeleriGetir
AS
BEGIN
    SELECT * FROM Subeler;
END;
GO


CREATE PROCEDURE sp_SehreGoreSube
    @Sehir NVARCHAR(50)
AS
BEGIN
    SELECT * FROM Subeler
    WHERE Sehir = @Sehir;
END;
GO


CREATE PROCEDURE sp_SubeTelefonGuncelle
    @SubeID INT,
    @YeniTelefon NVARCHAR(20)
AS
BEGIN
    UPDATE Subeler
    SET Telefon = @YeniTelefon
    WHERE SubeID = @SubeID;
END;
GO

EXEC sp_TumSubeleriGetir;
EXEC sp_SehreGoreSube @Sehir = 'Burdur';
EXEC sp_SubeTelefonGuncelle @SubeID = 7, @YeniTelefon = '0248 233 00 00';

DELETE FROM Subeler
WHERE SubeID IN (26, 36, 38, 40);
ALTER TABLE Subeler
ADD CONSTRAINT UQ_Subeler_SubeAdi UNIQUE (SubeAdi);
select * from Subeler
