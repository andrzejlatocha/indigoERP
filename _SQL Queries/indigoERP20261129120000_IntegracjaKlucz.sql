-- indigoERP: tabela dbo.IntegracjaKlucz (klucz idempotencji zapisów z integracji kaizenITSM).
-- Uruchamia administrator w SSMS: najpierw CERES (test), potem JAPET (produkcja). Skrypt idempotentny.

SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.IntegracjaKlucz', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IntegracjaKlucz
    (
        ikzID int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_IntegracjaKlucz PRIMARY KEY CLUSTERED,
        ikzKlucz varchar(64) NOT NULL,
        ikzTyp varchar(20) NOT NULL,
        ikzRekordID int NOT NULL,
        DataUtworzenie datetime NOT NULL CONSTRAINT DF_IntegracjaKlucz_DataUtworzenie DEFAULT (GETDATE())
    );
    CREATE UNIQUE INDEX UX_IntegracjaKlucz_01 ON dbo.IntegracjaKlucz (ikzKlucz);
    PRINT 'Utworzono dbo.IntegracjaKlucz';
END
ELSE
BEGIN
    PRINT 'dbo.IntegracjaKlucz już istnieje - bez zmian.';
END

-- Kontrola stanu (tylko odczyt).
SELECT COUNT(*) AS Kluczy FROM dbo.IntegracjaKlucz;
