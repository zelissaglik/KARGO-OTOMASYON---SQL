USE KargoDB;
GO

CREATE OR ALTER PROCEDURE sp_TumDurumlariGetir
AS
BEGIN
    SELECT * FROM KargoDurumlari;
END;
GO


CREATE OR ALTER PROCEDURE sp_DurumEkle
    @DurumAdi NVARCHAR(50),
    @Aciklama NVARCHAR(250)
AS
BEGIN
    INSERT INTO KargoDurumlari (DurumAdi, Aciklama)
    VALUES (@DurumAdi, @Aciklama);
END;
GO


CREATE  OR ALTER PROCEDURE sp_DurumAciklamaGuncelle
    @DurumID INT,
    @YeniAciklama NVARCHAR(250)
AS
BEGIN
    UPDATE KargoDurumlari
    SET Aciklama = @YeniAciklama
    WHERE DurumID = @DurumID;
END;
GO
EXEC sp_TumDurumlariGetir;
EXEC sp_DurumEkle @DurumAdi = 'İade sürecinde', @Aciklama = 'Kargo göndericiye iade edilmek üzere yola çıktı.';
EXEC sp_DurumAciklamaGuncelle @DurumID = 1, @YeniAciklama = 'Kargo şubeden kabul edildi, aktarma bekliyor.';