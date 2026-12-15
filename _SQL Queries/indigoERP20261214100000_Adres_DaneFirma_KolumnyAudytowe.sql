/*
  indigoERP - kolumny audytowe dla dbo.Adres, dbo.DaneFirma, dbo.DaneFirmaAdres, dbo.DaneFirmaKontakt
  Dodaje kolumny jak w AuditableEntity: DataUtworzenie, UtworzenieID, DataModyfikacja, ModyfikacjaID (NULL)
  oraz Usuniety (bit NOT NULL, domyslnie 0). Domyslne wartosci zgodne z konwencja projektu.
  Skrypt idempotentny: kolumna dodawana tylko wtedy, gdy jej brak. Cala zmiana w jednej transakcji.
  Kolejnosc: najpierw CERES (test), JAPET dopiero po zgodzie uzytkownika. Uruchamia uzytkownik w SSMS.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
USE [indigoERP];
GO
BEGIN TRANSACTION;

-- dbo.Adres
IF COL_LENGTH('dbo.Adres', 'DataUtworzenie') IS NULL ALTER TABLE dbo.Adres ADD DataUtworzenie datetime NULL CONSTRAINT DF_Adres_DataUtworzenie DEFAULT (GETDATE());
IF COL_LENGTH('dbo.Adres', 'UtworzenieID') IS NULL ALTER TABLE dbo.Adres ADD UtworzenieID int NULL CONSTRAINT DF_Adres_UtworzenieID DEFAULT (0);
IF COL_LENGTH('dbo.Adres', 'DataModyfikacja') IS NULL ALTER TABLE dbo.Adres ADD DataModyfikacja datetime NULL CONSTRAINT DF_Adres_DataModyfikacja DEFAULT (GETDATE());
IF COL_LENGTH('dbo.Adres', 'ModyfikacjaID') IS NULL ALTER TABLE dbo.Adres ADD ModyfikacjaID int NULL CONSTRAINT DF_Adres_ModyfikacjaID DEFAULT (0);
IF COL_LENGTH('dbo.Adres', 'Usuniety') IS NULL ALTER TABLE dbo.Adres ADD Usuniety bit NOT NULL CONSTRAINT DF_Adres_Usuniety DEFAULT (0);

-- dbo.DaneFirma
IF COL_LENGTH('dbo.DaneFirma', 'DataUtworzenie') IS NULL ALTER TABLE dbo.DaneFirma ADD DataUtworzenie datetime NULL CONSTRAINT DF_DaneFirma_DataUtworzenie DEFAULT (GETDATE());
IF COL_LENGTH('dbo.DaneFirma', 'UtworzenieID') IS NULL ALTER TABLE dbo.DaneFirma ADD UtworzenieID int NULL CONSTRAINT DF_DaneFirma_UtworzenieID DEFAULT (0);
IF COL_LENGTH('dbo.DaneFirma', 'DataModyfikacja') IS NULL ALTER TABLE dbo.DaneFirma ADD DataModyfikacja datetime NULL CONSTRAINT DF_DaneFirma_DataModyfikacja DEFAULT (GETDATE());
IF COL_LENGTH('dbo.DaneFirma', 'ModyfikacjaID') IS NULL ALTER TABLE dbo.DaneFirma ADD ModyfikacjaID int NULL CONSTRAINT DF_DaneFirma_ModyfikacjaID DEFAULT (0);
IF COL_LENGTH('dbo.DaneFirma', 'Usuniety') IS NULL ALTER TABLE dbo.DaneFirma ADD Usuniety bit NOT NULL CONSTRAINT DF_DaneFirma_Usuniety DEFAULT (0);

-- dbo.DaneFirmaAdres
IF COL_LENGTH('dbo.DaneFirmaAdres', 'DataUtworzenie') IS NULL ALTER TABLE dbo.DaneFirmaAdres ADD DataUtworzenie datetime NULL CONSTRAINT DF_DaneFirmaAdres_DataUtworzenie DEFAULT (GETDATE());
IF COL_LENGTH('dbo.DaneFirmaAdres', 'UtworzenieID') IS NULL ALTER TABLE dbo.DaneFirmaAdres ADD UtworzenieID int NULL CONSTRAINT DF_DaneFirmaAdres_UtworzenieID DEFAULT (0);
IF COL_LENGTH('dbo.DaneFirmaAdres', 'DataModyfikacja') IS NULL ALTER TABLE dbo.DaneFirmaAdres ADD DataModyfikacja datetime NULL CONSTRAINT DF_DaneFirmaAdres_DataModyfikacja DEFAULT (GETDATE());
IF COL_LENGTH('dbo.DaneFirmaAdres', 'ModyfikacjaID') IS NULL ALTER TABLE dbo.DaneFirmaAdres ADD ModyfikacjaID int NULL CONSTRAINT DF_DaneFirmaAdres_ModyfikacjaID DEFAULT (0);
IF COL_LENGTH('dbo.DaneFirmaAdres', 'Usuniety') IS NULL ALTER TABLE dbo.DaneFirmaAdres ADD Usuniety bit NOT NULL CONSTRAINT DF_DaneFirmaAdres_Usuniety DEFAULT (0);

-- dbo.DaneFirmaKontakt
IF COL_LENGTH('dbo.DaneFirmaKontakt', 'DataUtworzenie') IS NULL ALTER TABLE dbo.DaneFirmaKontakt ADD DataUtworzenie datetime NULL CONSTRAINT DF_DaneFirmaKontakt_DataUtworzenie DEFAULT (GETDATE());
IF COL_LENGTH('dbo.DaneFirmaKontakt', 'UtworzenieID') IS NULL ALTER TABLE dbo.DaneFirmaKontakt ADD UtworzenieID int NULL CONSTRAINT DF_DaneFirmaKontakt_UtworzenieID DEFAULT (0);
IF COL_LENGTH('dbo.DaneFirmaKontakt', 'DataModyfikacja') IS NULL ALTER TABLE dbo.DaneFirmaKontakt ADD DataModyfikacja datetime NULL CONSTRAINT DF_DaneFirmaKontakt_DataModyfikacja DEFAULT (GETDATE());
IF COL_LENGTH('dbo.DaneFirmaKontakt', 'ModyfikacjaID') IS NULL ALTER TABLE dbo.DaneFirmaKontakt ADD ModyfikacjaID int NULL CONSTRAINT DF_DaneFirmaKontakt_ModyfikacjaID DEFAULT (0);
IF COL_LENGTH('dbo.DaneFirmaKontakt', 'Usuniety') IS NULL ALTER TABLE dbo.DaneFirmaKontakt ADD Usuniety bit NOT NULL CONSTRAINT DF_DaneFirmaKontakt_Usuniety DEFAULT (0);

COMMIT TRANSACTION;
GO

-- Kontrola stanu (tylko odczyt): kazda z tabel powinna miec 5 kolumn audytowych.
SELECT t.name AS tabela, COUNT(c.column_id) AS kolumny_audytowe
FROM sys.tables t JOIN sys.columns c ON c.object_id = t.object_id
WHERE SCHEMA_NAME(t.schema_id) = 'dbo' AND t.name IN ('Adres','DaneFirma','DaneFirmaAdres','DaneFirmaKontakt')
  AND c.name IN ('DataUtworzenie','UtworzenieID','DataModyfikacja','ModyfikacjaID','Usuniety')
GROUP BY t.name ORDER BY t.name;
