CREATE TABLE Transactions (Reference nvarchar(64) PRIMARY KEY, AccountNumber nvarchar(32) NOT NULL, Amount decimal(18,2) NOT NULL, Kind nvarchar(32) NOT NULL, CreatedUtc datetime NOT NULL);
