USE BoardGameLibrary;
GO

INSERT INTO dbo.Category (Name, Description)
VALUES
    (N'Strategiczne', N'Gry wymagające planowania i podejmowania decyzji.'),
    (N'Rodzinne', N'Gry przeznaczone do wspólnej zabawy z rodziną.'),
    (N'Imprezowe', N'Gry towarzyskie dla większej grupy.');
GO

USE BoardGameLibrary;
GO

INSERT INTO dbo.Publisher (Name, Country)
VALUES
    (N'Wydawca Alfa', N'Polska'),
    (N'Wydawca Beta', N'Niemcy'),
    (N'Wydawca Gamma', N'Francja');
GO

USE BoardGameLibrary;
GO

INSERT INTO dbo.Customer (FirstName, LastName, Email, PhoneNumber)
VALUES
    (N'Anna', N'Kowalska', N'anna.kowalska@example.com', NULL),
    (N'Jan', N'Nowak', N'jan.nowak@example.com', NULL),
    (N'Adam', N'Nowak', N'adam.nowak@example.com', NULL);
GO

USE BoardGameLibrary;
GO

INSERT INTO dbo.Employee (FirstName, LastName, Email)
VALUES
    (N'Marta', N'Wiśniewska', N'marta.wisniewska@example.com'),
    (N'Piotr', N'Zieliński', N'piotr.zielinski@example.com');
GO