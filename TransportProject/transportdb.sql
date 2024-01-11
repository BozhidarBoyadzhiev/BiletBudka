CREATE DATABASE transportDB

USE transportDB

CREATE TABLE Users  (
    [UserId] INT PRIMARY KEY IDENTITY,
    [UserName] VARCHAR(50),
    [Password] VARCHAR(100),
    [UserLevel] VARCHAR(50) DEFAULT 'user',
    [Deleted] BIT DEFAULT 0
)

CREATE TABLE Tickets (
    [TicketId] INT PRIMARY KEY IDENTITY,
    [TypeOfVechicle] VARCHAR(50),
    [DeparturePlace] VARCHAR(50),
    [ArrivalPlace] VARCHAR(50),
    [TicketPrice] INT,
    [DepartureDate] DATE,
    [ArrivalDate] DATE,
    [Passed] BIT DEFAULT 0
)

CREATE TABLE ReservedTickets (
    [UserId] INT FOREIGN KEY REFERENCES Users([UserId]),
    [TicketId] INT FOREIGN KEY REFERENCES Tickets([TicketId]),
    PRIMARY KEY([UserId], [TicketId])
)

CREATE TABLE ActivityLog (
    [LogId] INT PRIMARY KEY IDENTITY,
    [UserId] INT FOREIGN KEY REFERENCES Users([UserId]),
    [Activity] VARCHAR(100),
    [Timestamp] DATETIME
)