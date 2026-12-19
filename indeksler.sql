USE KargoDB;
GO


CREATE NONCLUSTERED INDEX IX_Kargolar_TakipNo
ON dbo.Kargolar (TakipNo);
GO


CREATE NONCLUSTERED INDEX IX_Musteriler_Telefon
ON dbo.Musteriler (Telefon);
GO


CREATE NONCLUSTERED INDEX IX_KargoHareketleri_KargoID
ON dbo.KargoHareketleri (KargoID);
GO
USE KargoDB;
GO

SELECT KargoID, TakipNo 
FROM dbo.Kargolar 
WHERE TakipNo = 'KRG20260003';

SELECT MusteriID, Telefon 
FROM dbo.Musteriler 
WHERE Telefon = '05417300629';

SELECT HareketID, KargoID 
FROM dbo.KargoHareketleri 
WHERE KargoID = 5;