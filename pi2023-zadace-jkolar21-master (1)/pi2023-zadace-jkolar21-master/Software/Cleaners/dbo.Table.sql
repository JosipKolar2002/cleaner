CREATE TABLE [dbo].[Task]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [Name] NCHAR(20) NOT NULL, 
    [Description] NCHAR(50) NOT NULL, 
    [Duration] INT NOT NULL, 
    [StartTime] TIMESTAMP NOT NULL, 
    [Datum] DATE NOT NULL
)
