-- Safe to run more than once
IF DB_ID(N'HangmanDb') IS NULL
    CREATE DATABASE HangmanDb;
GO

USE HangmanDb;
GO

IF OBJECT_ID(N'dbo.Words', N'U') IS NULL
    CREATE TABLE dbo.Words (
        Id         INT IDENTITY(1,1) PRIMARY KEY,
        Category   NVARCHAR(50) NOT NULL,
        [Text]     NVARCHAR(50) NOT NULL,
        Difficulty TINYINT      NOT NULL CHECK (Difficulty BETWEEN 1 AND 3)
    );
GO

IF OBJECT_ID(N'dbo.GameSessions', N'U') IS NULL
    CREATE TABLE dbo.GameSessions (
        Id           INT IDENTITY(1,1) PRIMARY KEY,
        WordId       INT       NOT NULL REFERENCES dbo.Words(Id),
        WrongGuesses INT       NOT NULL,
        Won          BIT       NOT NULL,
        PlayedAt     DATETIME2 NOT NULL
    );
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Words)
    INSERT INTO dbo.Words (Category, [Text], Difficulty) VALUES
    (N'Animals', N'CAT', 1), (N'Animals', N'DOG', 1), (N'Animals', N'LION', 1), (N'Animals', N'FISH', 1), (N'Animals', N'BEAR', 1),
    (N'Animals', N'GIRAFFE', 2), (N'Animals', N'DOLPHIN', 2), (N'Animals', N'PENGUIN', 2), (N'Animals', N'LEOPARD', 2), (N'Animals', N'BUFFALO', 2),
    (N'Animals', N'RHINOCEROS', 3), (N'Animals', N'CHIMPANZEE', 3), (N'Animals', N'PLATYPUS', 3), (N'Animals', N'CHAMELEON', 3), (N'Animals', N'HEDGEHOG', 3),
    (N'Countries', N'PERU', 1), (N'Countries', N'CHAD', 1), (N'Countries', N'SPAIN', 1), (N'Countries', N'ITALY', 1), (N'Countries', N'CHINA', 1),
    (N'Countries', N'MOROCCO', 2), (N'Countries', N'BELGIUM', 2), (N'Countries', N'DENMARK', 2), (N'Countries', N'SENEGAL', 2), (N'Countries', N'VIETNAM', 2),
    (N'Countries', N'KYRGYZSTAN', 3), (N'Countries', N'LIECHTENSTEIN', 3), (N'Countries', N'MOZAMBIQUE', 3), (N'Countries', N'AZERBAIJAN', 3), (N'Countries', N'LUXEMBOURG', 3),
    (N'Fruits', N'APPLE', 1), (N'Fruits', N'PEAR', 1), (N'Fruits', N'KIWI', 1), (N'Fruits', N'PLUM', 1), (N'Fruits', N'LIME', 1),
    (N'Fruits', N'BANANA', 2), (N'Fruits', N'APRICOT', 2), (N'Fruits', N'COCONUT', 2), (N'Fruits', N'AVOCADO', 2), (N'Fruits', N'PAPAYA', 2),
    (N'Fruits', N'POMEGRANATE', 3), (N'Fruits', N'BLACKBERRY', 3), (N'Fruits', N'PERSIMMON', 3), (N'Fruits', N'TANGERINE', 3), (N'Fruits', N'PINEAPPLE', 3),
    (N'Sports', N'GOLF', 1), (N'Sports', N'JUDO', 1), (N'Sports', N'POLO', 1), (N'Sports', N'SURF', 1), (N'Sports', N'SWIM', 1),
    (N'Sports', N'TENNIS', 2), (N'Sports', N'HOCKEY', 2), (N'Sports', N'BOXING', 2), (N'Sports', N'CYCLING', 2), (N'Sports', N'ARCHERY', 2),
    (N'Sports', N'BADMINTON', 3), (N'Sports', N'GYMNASTICS', 3), (N'Sports', N'EQUESTRIAN', 3), (N'Sports', N'TRIATHLON', 3), (N'Sports', N'WEIGHTLIFTING', 3);
GO
