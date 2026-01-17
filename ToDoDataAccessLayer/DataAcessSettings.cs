using System;

namespace ToDoDataAccessLayer
{
    public static class DataAcessSettings
    {
        public static string connection_string = "Server = .;Database = ToDoDB;User Id = sa;Password = 123;";
    }
}

/*
 ================
     DataBase
 ================


CREATE DATABASE ToDoDB;

CREATE TABLE Cases(
CaseID SMALLINT PRIMARY KEY IDENTITY(1,1),
CaseName NVARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE Categories(
CategoryID SMALLINT PRIMARY KEY IDENTITY(1,1),
CategoryName NVARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE Tasks(
TaskID INT PRIMARY KEY IDENTITY(1,1),
Task NVARCHAR(200) NOT NULL,
StartDate DATETIME NOT NULL,
CaseID SMALLINT NOT NULL,
CategoryID SMALLINT NOT NULL,
FOREIGN KEY (CaseID) REFERENCES Cases(CaseID),
FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

CREATE TABLE DoneTasks(
DoneTaskID INT PRIMARY KEY IDENTITY(1,1),
TaskID INT NOT NULL,
Task NVARCHAR(200) NOT NULL,
StartDate DATETIME NOT NULL,
EndDate DATETIME NOT NULL,
[Case] NVARCHAR(50) NOT NULL,
Category NVARCHAR(50) NOT NULL
);

ALTER LOGIN sa WITH PASSWORD = '123';

INSERT INTO Cases (CaseName)
VALUES ('In Progress'),('Done');

INSERT INTO Categories(CategoryName)
VALUES ('None');

CREATE VIEW  ShortView AS
SELECT Tasks.Task,Categories.CategoryName AS Category,Cases.CaseName AS [Case]
FROM Tasks
INNER JOIN Cases
ON Tasks.CaseID = Cases.CaseID
INNER JOIN Categories
ON Tasks.CategoryID  = Categories.CategoryID;


CREATE VIEW FullView AS
SELECT ROW_NUMBER() OVER (ORDER BY TaskID) AS [Order], dbo.Tasks.Task, dbo.Tasks.StartDate AS [Start Date], dbo.Categories.CategoryName AS Category, dbo.Cases.CaseName AS [Case]
FROM   dbo.Cases INNER JOIN
             dbo.Tasks ON dbo.Cases.CaseID = dbo.Tasks.CaseID INNER JOIN
             dbo.Categories ON dbo.Tasks.CategoryID = dbo.Categories.CategoryID

Delete from Categories where CategoryName = '';

 */