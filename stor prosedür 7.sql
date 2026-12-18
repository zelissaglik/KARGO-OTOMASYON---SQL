USE KargoDB;
GO

CREATE OR ALTER PROCEDURE sp_TumHareketleriGetir
AS
BEGIN
    SELECT * FROM KargoHareketleri;
END;
GO

CREATE OR ALTER PROCEDURE sp_KargoyaGoreHareket
    @KargoID INT
AS
BEGIN
    SELECT * FROM KargoHareketleri
    WHERE KargoID = @KargoID;
END;
GO

CREATE OR ALTER PROCEDURE sp_HareketAciklamaGuncelle
    @HareketID INT,
    @YeniAciklama NVARCHAR(250)
AS
BEGIN
    UPDATE KargoHareketleri
    SET Aciklama = @YeniAciklama
    WHERE HareketID = @HareketID;
END;
GO
EXEC sp_TumHareketleriGetir;
EXEC sp_KargoyaGoreHareket @KargoID = 1;
EXEC sp_HareketAciklamaGuncelle @HareketID = 5, @YeniAciklama = 'Kargo aktarma merkezine ulaştı.';