USE KargoDB;
GO

CREATE OR ALTER PROCEDURE sp_TumMusterileriGetir
AS
BEGIN
    SELECT * FROM Musteriler;
END;
GO


CREATE OR ALTER PROCEDURE sp_SehreGoreMusteri
    @Sehir NVARCHAR(50)
AS
BEGIN
    SELECT * FROM Musteriler
    WHERE Sehir = @Sehir;
END;
GO


CREATE OR ALTER PROCEDURE sp_MusteriAdresGuncelle
    @MusteriID INT,
    @YeniAdres NVARCHAR(250)
AS
BEGIN
    UPDATE Musteriler
    SET Adres = @YeniAdres
    WHERE MusteriID = @MusteriID;
END;
GO
EXEC sp_TumMusterileriGetir;
EXEC sp_SehreGoreMusteri @Sehir = 'Burdur';
EXEC sp_MusteriAdresGuncelle @MusteriID = 7, @YeniAdres = 'Yeni Mahalle, Atatürk Cad. No:10 Burdur';